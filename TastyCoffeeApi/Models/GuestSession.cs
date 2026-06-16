namespace TastyCoffeeApi.Models;

public class GuestSession
{
    public int Id { get; set; }

    public string SessionKey { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime LastSeenAt { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public bool IsConverted { get; set; }

    public int? ConvertedUserId { get; set; }
}
