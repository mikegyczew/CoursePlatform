namespace Backend.Models;

public class SsoExchangeCode
{
    public required string CodeHash { get; set; }

    public int UserId { get; set; }

    public DateTime ExpiresAt { get; set; }
}
