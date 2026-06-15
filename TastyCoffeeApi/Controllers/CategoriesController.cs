using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TastyCoffeeApi.Data;

namespace TastyCoffeeApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly TastyCoffeeDbContext _dbContext;

    public CategoriesController(TastyCoffeeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var categories = await _dbContext.Categories
            .AsNoTracking()
            .OrderBy(category => category.Id)
            .Select(category => new
            {
                category.Id,
                category.Name
            })
            .ToListAsync();

        return Ok(categories);
    }
}
