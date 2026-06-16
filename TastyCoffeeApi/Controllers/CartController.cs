using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TastyCoffeeApi.Data;
using TastyCoffeeApi.Models;
using TastyCoffeeApi.Security;

namespace TastyCoffeeApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly TastyCoffeeDbContext _dbContext;

    public CartController(TastyCoffeeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        OwnerIdentity? owner = await ResolveOwnerAsync();

        if (owner is null)
            return Unauthorized(new { Message = "Owner is not resolved." });

        var items = await _dbContext.CartItems
            .AsNoTracking()
            .Where(item =>
                item.OwnerType == owner.Value.Type &&
                item.OwnerId == owner.Value.Id)
            .OrderBy(item => item.Id)
            .Select(item => new CartItemResponse(
                item.Id,
                item.OwnerType,
                item.OwnerId,
                item.VariantId,
                item.Quantity,
                item.Variant == null ? 0 : item.Variant.Price,
                item.Variant == null ? 0 : item.Quantity * item.Variant.Price,
                item.Variant == null ? null : item.Variant.ProductId,
                item.Variant == null || item.Variant.Product == null ? null : item.Variant.Product.Name,
                item.Variant == null || item.Variant.Product == null ? null : item.Variant.Product.Characteristics,
                item.Variant == null || item.Variant.PackageFormat == null ? null : item.Variant.PackageFormat.DisplayName,
                item.Variant == null || item.Variant.PackageFormat == null || item.Variant.PackageFormat.PackageUnit == null
                    ? null
                    : item.Variant.PackageFormat.PackageUnit.DisplayName,
                item.Variant == null ? 0 : item.Variant.PackageValue,
                item.Variant == null || item.Variant.Product == null
                    ? null
                    : item.Variant.Product.Images
                        .Where(image => image.PackageFormatId == null || image.PackageFormatId == item.Variant.PackageFormatId)
                        .OrderByDescending(image => image.PackageFormatId.HasValue)
                        .ThenBy(image => image.ImageType)
                        .ThenBy(image => image.Id)
                        .Select(image => image.ImagePath)
                        .FirstOrDefault()))
            .ToListAsync();

        return Ok(new
        {
            OwnerType = owner.Value.Type,
            OwnerId = owner.Value.Id,
            Items = items,
            TotalPrice = items.Sum(item => item.TotalPrice)
        });
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddItem([FromBody] AddCartItemRequest request)
    {
        OwnerIdentity? owner = await ResolveOwnerAsync();

        if (owner is null)
            return Unauthorized(new { Message = "Owner is not resolved." });

        var quantity = Math.Max(1, request.Quantity);
        var variantExists = await _dbContext.ProductVariants
            .AsNoTracking()
            .AnyAsync(variant => variant.Id == request.VariantId);

        if (!variantExists)
            return NotFound(new { Message = "Product variant not found." });

        var item = await _dbContext.CartItems
            .FirstOrDefaultAsync(cartItem =>
                cartItem.OwnerType == owner.Value.Type &&
                cartItem.OwnerId == owner.Value.Id &&
                cartItem.VariantId == request.VariantId);

        if (item is null)
        {
            item = new CartItem
            {
                OwnerType = owner.Value.Type,
                OwnerId = owner.Value.Id,
                VariantId = request.VariantId,
                Quantity = quantity
            };

            _dbContext.CartItems.Add(item);
        }
        else
        {
            item.Quantity += quantity;
        }

        await _dbContext.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), null, new
        {
            item.Id,
            item.OwnerType,
            item.OwnerId,
            item.VariantId,
            item.Quantity
        });
    }

    [HttpPut("items/{id:int}")]
    public async Task<IActionResult> UpdateItemQuantity(int id, [FromBody] UpdateCartItemQuantityRequest request)
    {
        OwnerIdentity? owner = await ResolveOwnerAsync();

        if (owner is null)
            return Unauthorized(new { Message = "Owner is not resolved." });

        var item = await _dbContext.CartItems
            .FirstOrDefaultAsync(cartItem => cartItem.Id == id);

        if (item is null)
            return NotFound();

        if (!IsOwner(item, owner.Value))
            return Forbid();

        if (request.Quantity <= 0)
        {
            _dbContext.CartItems.Remove(item);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }

        item.Quantity = request.Quantity;
        await _dbContext.SaveChangesAsync();

        return Ok(new
        {
            item.Id,
            item.OwnerType,
            item.OwnerId,
            item.VariantId,
            item.Quantity
        });
    }

    [HttpDelete("items/{id:int}")]
    public async Task<IActionResult> RemoveItem(int id)
    {
        OwnerIdentity? owner = await ResolveOwnerAsync();

        if (owner is null)
            return Unauthorized(new { Message = "Owner is not resolved." });

        var item = await _dbContext.CartItems
            .FirstOrDefaultAsync(cartItem => cartItem.Id == id);

        if (item is null)
            return NoContent();

        if (!IsOwner(item, owner.Value))
            return Forbid();

        _dbContext.CartItems.Remove(item);
        await _dbContext.SaveChangesAsync();

        return NoContent();
    }

    public record AddCartItemRequest(int VariantId, int Quantity = 1);

    public record UpdateCartItemQuantityRequest(int Quantity);

    public record CartItemResponse(
        int Id,
        OwnerType OwnerType,
        int OwnerId,
        int VariantId,
        int Quantity,
        decimal UnitPrice,
        decimal TotalPrice,
        int? ProductId,
        string? ProductName,
        string? ProductCharacteristics,
        string? PackageFormat,
        string? PackageUnit,
        int PackageValue,
        string? ImagePath);

    private Task<OwnerIdentity?> ResolveOwnerAsync()
    {
        return OwnerContext.ResolveAsync(HttpContext, _dbContext);
    }

    private static bool IsOwner(CartItem item, OwnerIdentity owner)
    {
        return item.OwnerType == owner.Type &&
            item.OwnerId == owner.Id;
    }
}
