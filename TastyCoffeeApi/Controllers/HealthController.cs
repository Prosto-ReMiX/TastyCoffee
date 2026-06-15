using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TastyCoffeeApi.Data;

namespace TastyCoffeeApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly TastyCoffeeDbContext _dbContext;

    public HealthController(TastyCoffeeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var canConnect = await _dbContext.Database.CanConnectAsync();

        return Ok(new
        {
            Status = "OK",
            Database = canConnect ? "Available" : "Unavailable",
            CheckedAt = DateTime.UtcNow
        });
    }
}
