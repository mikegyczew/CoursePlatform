using System.Security.Cryptography;
using System.Text;
using Backend.DTOs;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("sso")]
public sealed class PortfolioHubSsoController : ControllerBase
{
    private const string DefaultCallbackUrl =
        "https://courseplatformfront.onrender.com/sso/callback";
    private const string FrontendOrigin =
        "https://courseplatformfront.onrender.com";
    private readonly IPortfolioHubSsoService _ssoService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<PortfolioHubSsoController> _logger;

    public PortfolioHubSsoController(
        IPortfolioHubSsoService ssoService,
        IConfiguration configuration,
        ILogger<PortfolioHubSsoController> logger
    )
    {
        _ssoService = ssoService;
        _configuration = configuration;
        _logger = logger;
    }

    [HttpPost("consume")]
    [Consumes("application/x-www-form-urlencoded")]
    public async Task<IActionResult> Consume(
        [FromForm] string? ticket,
        CancellationToken cancellationToken
    )
    {
        Response.Headers.CacheControl = "no-store";
        if (string.IsNullOrWhiteSpace(ticket))
        {
            return RedirectToSsoError();
        }

        try
        {
            var code = await _ssoService.ConsumeTicketAsync(
                ticket,
                cancellationToken
            );
            if (code is null)
            {
                return RedirectToSsoError();
            }

            return Redirect($"{GetCallbackUrl()}?code={Uri.EscapeDataString(code)}");
        }
        catch (PortfolioHubSsoConfigurationException exception)
        {
            _logger.LogError(
                exception,
                "Portfolio Hub SSO is unavailable because its server configuration is invalid."
            );
            return Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Logowanie SSO jest obecnie niedostępne."
            );
        }
    }

    private IActionResult RedirectToSsoError() =>
        Redirect($"{GetCallbackUrl()}?error=sso_failed");

    [HttpPost("exchange")]
    [ProducesResponseType<AuthResponseDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Exchange(
        [FromBody] SsoExchangeRequest request,
        CancellationToken cancellationToken
    )
    {
        Response.Headers.CacheControl = "no-store";
        var result = await _ssoService.ExchangeCodeAsync(
            request.Code,
            cancellationToken
        );
        return result is null
            ? Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Kod logowania jest nieprawidłowy, wygasł lub został już użyty."
            })
            : Ok(result);
    }

    [HttpGet("status")]
    [ProducesResponseType<PortfolioHubSsoStatusResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Status(
        CancellationToken cancellationToken
    )
    {
        Response.Headers.CacheControl = "no-store";
        try
        {
            if (!IsHubStatusRequest())
            {
                return Unauthorized();
            }

            var isOnline = await _ssoService.IsConfiguredUserOnlineAsync(
                cancellationToken
            );
            return Ok(new PortfolioHubSsoStatusResponse(
                isOnline ? "online" : "offline"
            ));
        }
        catch (PortfolioHubSsoConfigurationException exception)
        {
            _logger.LogError(
                exception,
                "Portfolio Hub SSO status polling is unavailable because its server configuration is invalid."
            );
            return Problem(
                statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "Status logowania jest obecnie niedostępny."
            );
        }
    }

    private bool IsHubStatusRequest()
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

        const string bearerPrefix = "Bearer ";
        var authorization = Request.Headers.Authorization.ToString();
        if (!authorization.StartsWith(
                bearerPrefix,
                StringComparison.OrdinalIgnoreCase
            ))
        {
            return false;
        }

        var suppliedSecret = Encoding.UTF8.GetBytes(
            authorization[bearerPrefix.Length..]
        );
        var configuredSecret = Encoding.UTF8.GetBytes(secret);
        return suppliedSecret.Length == configuredSecret.Length
            && CryptographicOperations.FixedTimeEquals(
                suppliedSecret,
                configuredSecret
            );
    }

    private string GetCallbackUrl()
    {
        var configuredUrl = _configuration[
            "PortfolioHubSso:FrontendCallbackUrl"
        ];
        if (string.IsNullOrWhiteSpace(configuredUrl))
        {
            return DefaultCallbackUrl;
        }

        if (
            Uri.TryCreate(configuredUrl, UriKind.Absolute, out var callbackUri)
            && string.Equals(callbackUri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal)
            && string.Equals(callbackUri.GetLeftPart(UriPartial.Authority), FrontendOrigin, StringComparison.Ordinal)
            && string.Equals(callbackUri.AbsolutePath, "/sso/callback", StringComparison.Ordinal)
            && string.IsNullOrEmpty(callbackUri.Query)
            && string.IsNullOrEmpty(callbackUri.Fragment)
        )
        {
            return configuredUrl;
        }

        _logger.LogError(
            "Portfolio Hub SSO callback configuration must use the fixed frontend callback URL."
        );
        return DefaultCallbackUrl;
    }
}
