using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TastyCoffeeApi.Data;
using TastyCoffeeApi.Models;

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
    public async Task<IActionResult> Get([FromQuery] int userId = 0)
    {
        var items = await _dbContext.CartItems
            .AsNoTracking()
            .Where(item => item.UserId == userId)
            .OrderBy(item => item.Id)
            .Select(item => new CartItemResponse(
                item.Id,
                item.UserId,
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
            UserId = userId,
            Items = items,
            TotalPrice = items.Sum(item => item.TotalPrice)
        });
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddItem([FromBody] AddCartItemRequest request)
    {
        var quantity = Math.Max(1, request.Quantity);
        var variantExists = await _dbContext.ProductVariants
            .AsNoTracking()
            .AnyAsync(variant => variant.Id == request.VariantId);

        if (!variantExists)
        {
            return NotFound(new { Message = "Product variant not found." });
        }

        var item = await _dbContext.CartItems
            .FirstOrDefaultAsync(cartItem => cartItem.UserId == request.UserId && cartItem.VariantId == request.VariantId);

        if (item is null)
        {
            item = new CartItem
            {
                UserId = request.UserId,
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

        return CreatedAtAction(nameof(Get), new { userId = item.UserId }, new
        {
            item.Id,
            item.UserId,
            item.VariantId,
            item.Quantity
        });
    }

    [HttpPut("items/{id:int}")]
    public async Task<IActionResult> UpdateItemQuantity(int id, [FromBody] UpdateCartItemQuantityRequest request)
    {
        var item = await _dbContext.CartItems.FirstOrDefaultAsync(cartItem => cartItem.Id == id);

        if (item is null)
        {
            return NotFound();
        }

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
            item.UserId,
            item.VariantId,
            item.Quantity
        });
    }

    [HttpDelete("items/{id:int}")]
    public async Task<IActionResult> RemoveItem(int id)
    {
        var item = await _dbContext.CartItems.FirstOrDefaultAsync(cartItem => cartItem.Id == id);

        if (item is null)
        {
            return NoContent();
        }

        _dbContext.CartItems.Remove(item);
        await _dbContext.SaveChangesAsync();

        return NoContent();
    }

    public record AddCartItemRequest(int VariantId, int Quantity = 1, int UserId = 0);

    public record UpdateCartItemQuantityRequest(int Quantity);

    public record CartItemResponse(
        int Id,
        int UserId,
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
}
