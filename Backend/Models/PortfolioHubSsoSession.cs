namespace Backend.Models;

public class PortfolioHubSsoSession
{
    public required string TokenId { get; set; }

    public int UserId { get; set; }

    public DateTime ExpiresAt { get; set; }
}
