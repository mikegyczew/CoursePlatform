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
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Brakuje biletu SSO."
            });
        }

        try
        {
            var code = await _ssoService.ConsumeTicketAsync(
                ticket,
                cancellationToken
            );
            if (code is null)
            {
                return Unauthorized(new ProblemDetails
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title = "Bilet SSO jest nieprawidłowy, wygasł lub został już użyty."
                });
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
