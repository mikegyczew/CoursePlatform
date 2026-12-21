namespace Backend.Models;

public class SsoTicketReplay
{
    public required string TicketIdHash { get; set; }

    public DateTime ExpiresAt { get; set; }
}
