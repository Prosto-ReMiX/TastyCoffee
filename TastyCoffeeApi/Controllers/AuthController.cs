using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TastyCoffeeApi.Data;
using TastyCoffeeApi.Models;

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

        return Ok(CreateAuthResponse(user));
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

        return Ok(CreateAuthResponse(user));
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

        return user is null
            ? NotFound()
            : Ok(new UserResponse(
                user.Id,
                user.FirstName,
                user.LastName,
                user.Role,
                user.Phone,
                user.Email,
                user.Address));
    }

    private AuthResponse CreateAuthResponse(User user)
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

        return new AuthResponse(
            new UserResponse(
                user.Id,
                user.FirstName,
                user.LastName,
                user.Role,
                user.Phone,
                user.Email,
                user.Address),
            new JwtSecurityTokenHandler().WriteToken(token),
            expiresAt);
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
        string? Address);
}
