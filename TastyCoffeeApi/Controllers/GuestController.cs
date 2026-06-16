using Microsoft.AspNetCore.Mvc;
using TastyCoffeeApi.Data;
using TastyCoffeeApi.Models;

namespace TastyCoffeeApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GuestController : ControllerBase
{
    private readonly TastyCoffeeDbContext _dbContext;

    public GuestController(TastyCoffeeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpPost("session")]
    public async Task<IActionResult> CreateSession()
    {
        DateTime now = DateTime.UtcNow;

        var session = new GuestSession
        {
            SessionKey = Guid.NewGuid().ToString("N"),
            CreatedAt = now,
            LastSeenAt = now,
            ExpiresAt = now.AddDays(30)
        };

        _dbContext.GuestSessions.Add(session);
        await _dbContext.SaveChangesAsync();

        return Ok(new
        {
            session.SessionKey,
            session.ExpiresAt
        });
    }
}
