using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TastyCoffeeApi.Data;
using TastyCoffeeApi.Models;
using TastyCoffeeApi.Security;

namespace TastyCoffeeApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly TastyCoffeeDbContext _dbContext;
    private readonly IConfiguration _configuration;

    public AuthController(
        TastyCoffeeDbContext dbContext,
        IConfiguration configuration)
    {
        _dbContext = dbContext;
        _configuration = configuration;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { Message = "Email and password are required." });
        }

        bool exists = await _dbContext.Users
            .AsNoTracking()
            .AnyAsync(user => user.Email == request.Email);

        if (exists)
        {
            return Conflict(new { Message = "User already exists." });
        }

        var user = new User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            Phone = request.Phone,
            Address = request.Address,
            Role = "User",
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password)
        };

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync();
        await ConvertGuestSessionAsync(user.Id);

        return Ok(await CreateAuthResponseAsync(user));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        User? user = await _dbContext.Users
            .FirstOrDefaultAsync(user => user.Email == request.Email);

        if (user is null ||
            string.IsNullOrWhiteSpace(user.Password) ||
            !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
        {
            return Unauthorized(new { Message = "Invalid email or password." });
        }

        await ConvertGuestSessionAsync(user.Id);

        return Ok(await CreateAuthResponseAsync(user));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        string? userId =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out int id))
        {
            return Unauthorized();
        }

        User? user = await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Id == id);

        if (user is null)
        {
            return NotFound();
        }

        int ordersCount = await GetOrdersCountAsync(user.Id);

        return Ok(new UserResponse(
            user.Id,
            user.FirstName,
            user.LastName,
            user.Role,
            user.Phone,
            user.Email,
            user.Address,
            ordersCount));
    }

    [Authorize]
    [HttpPut("me")]
    public async Task<IActionResult> UpdateMe(UpdateUserRequest request)
    {
        string? userId =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out int id))
        {
            return Unauthorized();
        }

        User? user = await _dbContext.Users
            .FirstOrDefaultAsync(user => user.Id == id);

        if (user is null)
        {
            return NotFound();
        }

        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        user.Phone = request.Phone;
        user.Email = request.Email;
        user.Address = request.Address;

        await _dbContext.SaveChangesAsync();

        int ordersCount = await GetOrdersCountAsync(user.Id);

        return Ok(new UserResponse(
            user.Id,
            user.FirstName,
            user.LastName,
            user.Role,
            user.Phone,
            user.Email,
            user.Address,
            ordersCount));
    }

    private async Task<AuthResponse> CreateAuthResponseAsync(User user)
    {
        int expiresMinutes =
            _configuration.GetValue("Jwt:ExpiresMinutes", 120);

        DateTime expiresAt = DateTime.UtcNow.AddMinutes(expiresMinutes);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Email ?? string.Empty),
            new Claim(ClaimTypes.Role, user.Role ?? "User")
        };

        string jwtKey = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("JWT key is not configured.");

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        int ordersCount = await GetOrdersCountAsync(user.Id);

        return new AuthResponse(
            new UserResponse(
                user.Id,
                user.FirstName,
                user.LastName,
                user.Role,
                user.Phone,
                user.Email,
                user.Address,
                ordersCount),
            new JwtSecurityTokenHandler().WriteToken(token),
            expiresAt);
    }

    private Task<int> GetOrdersCountAsync(int userId)
    {
        return _dbContext.Orders.CountAsync(order =>
            order.OwnerType == OwnerType.User &&
            order.OwnerId == userId);
    }

    private async Task ConvertGuestSessionAsync(int userId)
    {
        string? sessionKey =
            HttpContext.Request.Headers[OwnerContext.GuestSessionHeader]
                .FirstOrDefault();

        if (string.IsNullOrWhiteSpace(sessionKey))
            return;

        GuestSession? session = await _dbContext.GuestSessions
            .FirstOrDefaultAsync(item =>
                item.SessionKey == sessionKey &&
                !item.IsConverted);

        if (session is null)
            return;

        await MoveGuestFavoritesAsync(session.Id, userId);
        await MoveGuestCartAsync(session.Id, userId);
        await MoveGuestOrdersAsync(session.Id, userId);

        session.IsConverted = true;
        session.ConvertedUserId = userId;
        session.LastSeenAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();
    }

    private async Task MoveGuestFavoritesAsync(int guestId, int userId)
    {
        List<Favorite> guestFavorites = await _dbContext.Favorites
            .Where(item =>
                item.OwnerType == OwnerType.Guest &&
                item.OwnerId == guestId)
            .ToListAsync();

        foreach (Favorite favorite in guestFavorites)
        {
            bool exists = await _dbContext.Favorites.AnyAsync(item =>
                item.OwnerType == OwnerType.User &&
                item.OwnerId == userId &&
                item.ProductId == favorite.ProductId);

            if (exists)
            {
                _dbContext.Favorites.Remove(favorite);
                continue;
            }

            favorite.OwnerType = OwnerType.User;
            favorite.OwnerId = userId;
        }
    }

    private async Task MoveGuestCartAsync(int guestId, int userId)
    {
        List<CartItem> guestItems = await _dbContext.CartItems
            .Where(item =>
                item.OwnerType == OwnerType.Guest &&
                item.OwnerId == guestId)
            .ToListAsync();

        foreach (CartItem guestItem in guestItems)
        {
            CartItem? userItem = await _dbContext.CartItems
                .FirstOrDefaultAsync(item =>
                    item.OwnerType == OwnerType.User &&
                    item.OwnerId == userId &&
                    item.VariantId == guestItem.VariantId);

            if (userItem is not null)
            {
                userItem.Quantity += guestItem.Quantity;
                _dbContext.CartItems.Remove(guestItem);
                continue;
            }

            guestItem.OwnerType = OwnerType.User;
            guestItem.OwnerId = userId;
        }
    }

    private async Task MoveGuestOrdersAsync(int guestId, int userId)
    {
        List<Order> guestOrders = await _dbContext.Orders
            .Where(item =>
                item.OwnerType == OwnerType.Guest &&
                item.OwnerId == guestId)
            .ToListAsync();

        foreach (Order order in guestOrders)
        {
            order.OwnerType = OwnerType.User;
            order.OwnerId = userId;
        }
    }

    public record LoginRequest(
        string Email,
        string Password);

    public record RegisterRequest(
        string FirstName,
        string LastName,
        string Email,
        string Phone,
        string Password,
        string? Address);

    public record UpdateUserRequest(
        string? FirstName,
        string? LastName,
        string? Phone,
        string? Email,
        string? Address);

    public record AuthResponse(
        UserResponse User,
        string Token,
        DateTime ExpiresAt);

    public record UserResponse(
        int Id,
        string? FirstName,
        string? LastName,
        string? Role,
        string? Phone,
        string? Email,
        string? Address,
        int OrdersCount);
}
