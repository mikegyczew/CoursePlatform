using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Text;
using Backend.Data;
using Backend.DTOs;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Backend.Services;

public sealed class PortfolioHubSsoService : IPortfolioHubSsoService
{
    private static readonly TimeSpan ClockSkew = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan MaximumTicketLifetime = TimeSpan.FromSeconds(60);
    private readonly CourseDbContext _dbContext;
    private readonly AuthService _authService;
    private readonly ILogger<PortfolioHubSsoService> _logger;

    public PortfolioHubSsoService(
        CourseDbContext dbContext,
        AuthService authService,
        ILogger<PortfolioHubSsoService> logger
    )
    {
        _dbContext = dbContext;
        _authService = authService;
        _logger = logger;
    }

    public async Task<string?> ConsumeTicketAsync(
        string ticket,
        CancellationToken cancellationToken
    )
    {
        if (string.IsNullOrWhiteSpace(ticket) || ticket.Length > 8192)
        {
            return null;
        }

        var (subject, ticketId, expiresAt) = ValidateTicket(ticket);
        if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(ticketId))
        {
            _logger.LogWarning(
                "Portfolio Hub SSO rejected a ticket because JWT validation failed."
            );
            return null;
        }

        var user = await _authService.FindPortfolioHubSsoUserAsync(
            subject,
            cancellationToken
        );
        if (user is null)
        {
            _logger.LogWarning(
                "Portfolio Hub SSO rejected a ticket because it did not match one unique, configured, confirmed account."
            );
            return null;
        }

        var now = DateTime.UtcNow;
        var ticketIdHash = Hash(ticketId);
        await _dbContext.SsoTicketReplays
            .Where(item => item.ExpiresAt <= now)
            .ExecuteDeleteAsync(cancellationToken);

        var inserted = await _dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"""
            INSERT INTO "SsoTicketReplays" ("TicketIdHash", "ExpiresAt")
            VALUES ({ticketIdHash}, {expiresAt.Add(ClockSkew)})
            ON CONFLICT ("TicketIdHash") DO NOTHING
            """,
            cancellationToken
        );
        if (inserted != 1)
        {
            _logger.LogWarning(
                "Portfolio Hub SSO rejected a previously used ticket identifier."
            );
            return null;
        }

        await _dbContext.SsoExchangeCodes
            .Where(item => item.ExpiresAt <= now)
            .ExecuteDeleteAsync(cancellationToken);

        var code = CreateRandomToken();
        _dbContext.SsoExchangeCodes.Add(new SsoExchangeCode
        {
            CodeHash = Hash(code),
            UserId = user.Id,
            ExpiresAt = now.AddSeconds(60)
        });
        await _dbContext.SaveChangesAsync(cancellationToken);
        return code;
    }

    public async Task<AuthResponseDto?> ExchangeCodeAsync(
        string code,
        CancellationToken cancellationToken
    )
    {
        if (string.IsNullOrWhiteSpace(code) || code.Length > 128)
        {
            return null;
        }

        var codeHash = Hash(code);
        var now = DateTime.UtcNow;
        var exchange = await _dbContext.SsoExchangeCodes
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.CodeHash == codeHash && item.ExpiresAt > now,
                cancellationToken
            );
        if (exchange is null)
        {
            return null;
        }

        var deleted = await _dbContext.SsoExchangeCodes
            .Where(item =>
                item.CodeHash == codeHash && item.ExpiresAt > DateTime.UtcNow
            )
            .ExecuteDeleteAsync(cancellationToken);
        if (deleted != 1)
        {
            return null;
        }

        return await _authService.CreatePortfolioHubSsoAuthResponseAsync(
            exchange.UserId,
            cancellationToken
        );
    }

    private static (string Subject, string TicketId, DateTime ExpiresAt)
        ValidateTicket(string ticket)
    {
        var secret = Environment.GetEnvironmentVariable(
            "PORTFOLIO_HUB_SSO_SECRET"
        );
        if (
            string.IsNullOrWhiteSpace(secret)
            || Encoding.UTF8.GetByteCount(secret) < 32
        )
        {
            throw new PortfolioHubSsoConfigurationException(
                "PORTFOLIO_HUB_SSO_SECRET is missing or too short."
            );
        }

        try
        {
            var handler = new JwtSecurityTokenHandler
            {
                MapInboundClaims = false
            };
            var principal = handler.ValidateToken(
                ticket,
                new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = "PortfolioHub",
                    ValidateAudience = true,
                    ValidAudience = "course-platform",
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(secret)
                    ),
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    RequireExpirationTime = true,
                    ValidateLifetime = true,
                    ClockSkew = ClockSkew
                },
                out var validatedToken
            );

            if (
                validatedToken is not JwtSecurityToken jwt
                || !string.Equals(
                    jwt.Header.Alg,
                    SecurityAlgorithms.HmacSha256,
                    StringComparison.Ordinal
                )
                || !string.Equals(jwt.Issuer, "PortfolioHub", StringComparison.Ordinal)
                || jwt.Audiences.Count() != 1
                || !string.Equals(
                    jwt.Audiences.Single(),
                    "course-platform",
                    StringComparison.Ordinal
                )
            )
            {
                return default;
            }

            var subject = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            var ticketId = principal.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
            if (
                string.IsNullOrWhiteSpace(subject)
                || string.IsNullOrWhiteSpace(ticketId)
                || !jwt.Payload.TryGetValue("iat", out var issuedAtValue)
                || !jwt.Payload.TryGetValue("exp", out var expiresAtValue)
                || !TryReadNumericDate(issuedAtValue, out var issuedAtSeconds)
                || !TryReadNumericDate(expiresAtValue, out var expiresAtSeconds)
            )
            {
                return default;
            }

            var issuedAt = DateTimeOffset.FromUnixTimeSeconds(issuedAtSeconds);
            var expiresAt = DateTimeOffset.FromUnixTimeSeconds(expiresAtSeconds);
            var now = DateTimeOffset.UtcNow;
            if (
                issuedAt > now.Add(ClockSkew)
                || issuedAt < now.Subtract(MaximumTicketLifetime + ClockSkew)
                || expiresAt <= issuedAt
                || expiresAt - issuedAt > MaximumTicketLifetime
            )
            {
                return default;
            }

            return (subject, ticketId, expiresAt.UtcDateTime);
        }
        catch (Exception exception) when (
            exception is SecurityTokenException
            or ArgumentException
            or FormatException
        )
        {
            return default;
        }
    }

    private static bool TryReadNumericDate(object? value, out long seconds)
    {
        switch (value)
        {
            case long longValue:
                seconds = longValue;
                return true;
            case int intValue:
                seconds = intValue;
                return true;
            default:
                seconds = 0;
                return false;
        }
    }

    private static string CreateRandomToken() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

    private static string Hash(string value) =>
        Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(value))
        );
}
