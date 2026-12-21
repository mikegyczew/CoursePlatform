namespace Backend.DTOs;

/// <summary>Reports whether the configured Portfolio Hub user has an active session.</summary>
public sealed record PortfolioHubSsoStatusResponse(string Status);
