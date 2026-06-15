using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TastyCoffeeApi.Data;
using TastyCoffeeApi.Models;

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
    public async Task<IActionResult> Get([FromQuery] int userId = 0)
    {
        var favorites = await _dbContext.Favorites
            .AsNoTracking()
            .Where(favorite => favorite.UserId == userId)
            .OrderBy(favorite => favorite.Id)
            .Select(favorite => new
            {
                favorite.Id,
                favorite.ProductId,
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
    public async Task<IActionResult> GetStatus(int productId, [FromQuery] int userId = 0)
    {
        var isFavorite = await _dbContext.Favorites
            .AsNoTracking()
            .AnyAsync(favorite => favorite.UserId == userId && favorite.ProductId == productId);

        return Ok(new
        {
            ProductId = productId,
            UserId = userId,
            IsFavorite = isFavorite
        });
    }

    [HttpPost("{productId:int}")]
    public async Task<IActionResult> Add(int productId, [FromQuery] int userId = 0)
    {
        var productExists = await _dbContext.Products
            .AsNoTracking()
            .AnyAsync(product => product.Id == productId);

        if (!productExists)
        {
            return NotFound(new { Message = "Product not found." });
        }

        var favorite = await _dbContext.Favorites
            .FirstOrDefaultAsync(item => item.UserId == userId && item.ProductId == productId);

        if (favorite is not null)
        {
            return Ok(new
            {
                favorite.Id,
                favorite.UserId,
                favorite.ProductId,
                IsFavorite = true
            });
        }

        favorite = new Favorite
        {
            UserId = userId,
            ProductId = productId
        };

        _dbContext.Favorites.Add(favorite);
        await _dbContext.SaveChangesAsync();

        return CreatedAtAction(nameof(GetStatus), new { productId, userId }, new
        {
            favorite.Id,
            favorite.UserId,
            favorite.ProductId,
            IsFavorite = true
        });
    }

    [HttpDelete("{productId:int}")]
    public async Task<IActionResult> Remove(int productId, [FromQuery] int userId = 0)
    {
        var favorite = await _dbContext.Favorites
            .FirstOrDefaultAsync(item => item.UserId == userId && item.ProductId == productId);

        if (favorite is null)
        {
            return NoContent();
        }

        _dbContext.Favorites.Remove(favorite);
        await _dbContext.SaveChangesAsync();

        return NoContent();
    }
}
