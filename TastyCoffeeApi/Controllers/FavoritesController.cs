using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TastyCoffeeApi.Data;
using TastyCoffeeApi.Models;
using TastyCoffeeApi.Security;

namespace TastyCoffeeApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FavoritesController : ControllerBase
{
    private readonly TastyCoffeeDbContext _dbContext;

    public FavoritesController(TastyCoffeeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        OwnerIdentity? owner = await ResolveOwnerAsync();

        if (owner is null)
            return Unauthorized(new { Message = "Owner is not resolved." });

        var favorites = await _dbContext.Favorites
            .AsNoTracking()
            .Where(favorite =>
                favorite.OwnerType == owner.Value.Type &&
                favorite.OwnerId == owner.Value.Id)
            .OrderBy(favorite => favorite.Id)
            .Select(favorite => new
            {
                favorite.Id,
                favorite.ProductId,
                favorite.OwnerType,
                favorite.OwnerId,
                Product = favorite.Product == null ? null : new
                {
                    favorite.Product.Id,
                    favorite.Product.Name,
                    favorite.Product.Characteristics,
                    favorite.Product.CategoryId,
                    CategoryName = favorite.Product.Category == null ? null : favorite.Product.Category.Name,
                    Images = favorite.Product.Images
                        .OrderBy(image => image.ImageType)
                        .ThenBy(image => image.Id)
                        .Select(image => new
                        {
                            image.Id,
                            image.ImagePath,
                            image.ImageType,
                            image.PackageFormatId
                        }),
                    Variants = favorite.Product.Variants
                        .OrderBy(variant => variant.Id)
                        .Select(variant => new
                        {
                            variant.Id,
                            variant.PackageFormatId,
                            variant.Price,
                            variant.PackageValue,
                            variant.QuantityInStock,
                            PackageFormat = variant.PackageFormat == null ? null : variant.PackageFormat.DisplayName,
                            PackageUnit = variant.PackageFormat == null || variant.PackageFormat.PackageUnit == null
                                ? null
                                : variant.PackageFormat.PackageUnit.DisplayName
                        })
                }
            })
            .ToListAsync();

        return Ok(favorites);
    }

    [HttpGet("{productId:int}/status")]
    public async Task<IActionResult> GetStatus(int productId)
    {
        OwnerIdentity? owner = await ResolveOwnerAsync();

        if (owner is null)
            return Unauthorized(new { Message = "Owner is not resolved." });

        var isFavorite = await _dbContext.Favorites
            .AsNoTracking()
            .AnyAsync(favorite =>
                favorite.OwnerType == owner.Value.Type &&
                favorite.OwnerId == owner.Value.Id &&
                favorite.ProductId == productId);

        return Ok(new
        {
            ProductId = productId,
            OwnerType = owner.Value.Type,
            OwnerId = owner.Value.Id,
            IsFavorite = isFavorite
        });
    }

    [HttpPost("{productId:int}")]
    public async Task<IActionResult> Add(int productId)
    {
        OwnerIdentity? owner = await ResolveOwnerAsync();

        if (owner is null)
            return Unauthorized(new { Message = "Owner is not resolved." });

        var productExists = await _dbContext.Products
            .AsNoTracking()
            .AnyAsync(product => product.Id == productId);

        if (!productExists)
            return NotFound(new { Message = "Product not found." });

        var favorite = await _dbContext.Favorites
            .FirstOrDefaultAsync(item =>
                item.OwnerType == owner.Value.Type &&
                item.OwnerId == owner.Value.Id &&
                item.ProductId == productId);

        if (favorite is not null)
        {
            return Ok(new
            {
                favorite.Id,
                favorite.OwnerType,
                favorite.OwnerId,
                favorite.ProductId,
                IsFavorite = true
            });
        }

        favorite = new Favorite
        {
            OwnerType = owner.Value.Type,
            OwnerId = owner.Value.Id,
            ProductId = productId
        };

        _dbContext.Favorites.Add(favorite);
        await _dbContext.SaveChangesAsync();

        return CreatedAtAction(nameof(GetStatus), new { productId }, new
        {
            favorite.Id,
            favorite.OwnerType,
            favorite.OwnerId,
            favorite.ProductId,
            IsFavorite = true
        });
    }

    [HttpDelete("{productId:int}")]
    public async Task<IActionResult> Remove(int productId)
    {
        OwnerIdentity? owner = await ResolveOwnerAsync();

        if (owner is null)
            return Unauthorized(new { Message = "Owner is not resolved." });

        var favorite = await _dbContext.Favorites
            .FirstOrDefaultAsync(item =>
                item.OwnerType == owner.Value.Type &&
                item.OwnerId == owner.Value.Id &&
                item.ProductId == productId);

        if (favorite is null)
            return NoContent();

        _dbContext.Favorites.Remove(favorite);
        await _dbContext.SaveChangesAsync();

        return NoContent();
    }

    private Task<OwnerIdentity?> ResolveOwnerAsync()
    {
        return OwnerContext.ResolveAsync(HttpContext, _dbContext);
    }
}
