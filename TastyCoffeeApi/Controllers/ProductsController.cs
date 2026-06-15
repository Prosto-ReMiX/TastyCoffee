using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TastyCoffeeApi.Data;

namespace TastyCoffeeApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly TastyCoffeeDbContext _dbContext;

    public ProductsController(TastyCoffeeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int? categoryId = null)
    {
        var query = _dbContext.Products.AsNoTracking();

        if (categoryId.HasValue)
        {
            query = query.Where(product => product.CategoryId == categoryId.Value);
        }

        var products = await query
            .OrderBy(product => product.Id)
            .Select(product => new
            {
                product.Id,
                product.Name,
                product.Characteristics,
                product.CategoryId,
                CategoryName = product.Category == null ? null : product.Category.Name,
                Images = product.Images
                    .OrderBy(image => image.ImageType)
                    .ThenBy(image => image.Id)
                    .Select(image => new
                    {
                        image.Id,
                        image.ImagePath,
                        image.ImageType,
                        image.PackageFormatId
                    }),
                Variants = product.Variants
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
            })
            .ToListAsync();

        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _dbContext.Products
            .AsNoTracking()
            .Where(product => product.Id == id)
            .Select(product => new
            {
                product.Id,
                product.Name,
                product.Characteristics,
                product.CategoryId,
                CategoryName = product.Category == null ? null : product.Category.Name,
                Images = product.Images
                    .OrderBy(image => image.ImageType)
                    .ThenBy(image => image.Id)
                    .Select(image => new
                    {
                        image.Id,
                        image.ImagePath,
                        image.ImageType,
                        image.PackageFormatId
                    }),
                Variants = product.Variants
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
            })
            .FirstOrDefaultAsync();

        return product is null ? NotFound() : Ok(product);
    }
}
