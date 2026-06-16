using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TastyCoffeeApi.Data;
using TastyCoffeeApi.Models;

namespace TastyCoffeeApi.Security;

public readonly record struct OwnerIdentity(
    OwnerType Type,
    int Id);

public static class OwnerContext
{
    public const string GuestSessionHeader = "X-Guest-Session";

    public static int? GetAuthenticatedUserId(ClaimsPrincipal user)
    {
        string? claimValue =
            user.FindFirstValue(ClaimTypes.NameIdentifier);

        return int.TryParse(claimValue, out int userId)
            ? userId
            : null;
    }

    public static async Task<OwnerIdentity?> ResolveAsync(
        HttpContext httpContext,
        TastyCoffeeDbContext dbContext)
    {
        int? userId = GetAuthenticatedUserId(httpContext.User);

        if (userId.HasValue)
        {
            return new OwnerIdentity(OwnerType.User, userId.Value);
        }

        string? sessionKey =
            httpContext.Request.Headers[GuestSessionHeader].FirstOrDefault();

        if (string.IsNullOrWhiteSpace(sessionKey))
        {
            return null;
        }

        GuestSession? session =
            await dbContext.GuestSessions
                .FirstOrDefaultAsync(x =>
                    x.SessionKey == sessionKey &&
                    !x.IsConverted);

        if (session is null)
        {
            return null;
        }

        session.LastSeenAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync();

        return new OwnerIdentity(OwnerType.Guest, session.Id);
    }
}
