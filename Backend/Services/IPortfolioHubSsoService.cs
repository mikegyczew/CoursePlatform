using Backend.DTOs;

namespace Backend.Services;

public interface IPortfolioHubSsoService
{
    Task<string?> ConsumeTicketAsync(
        string ticket,
        CancellationToken cancellationToken
    );

    Task<AuthResponseDto?> ExchangeCodeAsync(
        string code,
        CancellationToken cancellationToken
    );

    Task<bool> IsConfiguredUserOnlineAsync(
        CancellationToken cancellationToken
    );

    Task EndSessionAsync(
        string tokenId,
        CancellationToken cancellationToken
    );
}
