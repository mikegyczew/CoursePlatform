using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Text;
using Backend.Controllers;
using Backend.Data;
using Backend.DTOs;
using Backend.Models;
using Backend.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.IdentityModel.Tokens;

[assembly: Xunit.CollectionBehavior(DisableTestParallelization = true)]

namespace Backend.Tests;

public sealed class PortfolioHubSsoServiceTests
{
    private const string TestSecret =
        "unit-test-only-secret-not-for-production-123456";

    [Fact]
    public async Task ValidTicketExchangesForExistingDemoUserSession()
    {
        using var secret = SetSecret();
        await using var harness = await CreateHarnessAsync();

        var code = await harness.Sso.ConsumeTicketAsync(
            CreateTicket(),
            CancellationToken.None
        );

        Assert.NotNull(code);
        var response = await harness.Sso.ExchangeCodeAsync(
            code,
            CancellationToken.None
        );
        Assert.NotNull(response);
        Assert.Equal(harness.User.Id, response.UserId);
        Assert.Equal(harness.User.Email, response.Email);
        Assert.Equal(harness.User.Name, response.Name);
        Assert.Equal("User", response.Role);
        Assert.False(string.IsNullOrWhiteSpace(response.Token));
    }

    [Fact]
    public async Task RejectsTicketWithInvalidSignature()
    {
        using var secret = SetSecret();
        await using var harness = await CreateHarnessAsync();

        var code = await harness.Sso.ConsumeTicketAsync(
            CreateTicket(signingKey: "different-test-secret-012345678901234"),
            CancellationToken.None
        );

        Assert.Null(code);
    }

    [Theory]
    [InlineData("OtherIssuer", "course-platform")]
    [InlineData("PortfolioHub", "other-audience")]
    public async Task RejectsTicketWithInvalidIssuerOrAudience(
        string issuer,
        string audience
    )
    {
        using var secret = SetSecret();
        await using var harness = await CreateHarnessAsync();

        var code = await harness.Sso.ConsumeTicketAsync(
            CreateTicket(issuer: issuer, audience: audience),
            CancellationToken.None
        );

        Assert.Null(code);
    }

    [Fact]
    public async Task RejectsExpiredTicket()
    {
        using var secret = SetSecret();
        await using var harness = await CreateHarnessAsync();

        var code = await harness.Sso.ConsumeTicketAsync(
            CreateTicket(
                issuedAt: DateTimeOffset.UtcNow.AddMinutes(-2),
                expiresAt: DateTimeOffset.UtcNow.AddMinutes(-1)
            ),
            CancellationToken.None
        );

        Assert.Null(code);
    }

    [Fact]
    public async Task AcceptsNumericDateClaimsEncodedAsIntegerStrings()
    {
        using var secret = SetSecret();
        await using var harness = await CreateHarnessAsync();

        var code = await harness.Sso.ConsumeTicketAsync(
            CreateTicket(numericDatesAsStrings: true),
            CancellationToken.None
        );

        Assert.NotNull(code);
    }

    [Fact]
    public async Task RejectsUnconfiguredUser()
    {
        using var secret = SetSecret();
        await using var harness = await CreateHarnessAsync();

        var code = await harness.Sso.ConsumeTicketAsync(
            CreateTicket(subject: "unconfigured@example.invalid"),
            CancellationToken.None
        );

        Assert.Null(code);
    }

    [Fact]
    public async Task FindsConfiguredTestUserByNameWhenNoEmailIsConfigured()
    {
        using var secret = SetSecret();
        await using var harness = await CreateHarnessAsync(
            userName: "TestUser",
            configureDemoEmail: false
        );

        var code = await harness.Sso.ConsumeTicketAsync(
            CreateTicket(),
            CancellationToken.None
        );

        Assert.NotNull(code);
        var response = await harness.Sso.ExchangeCodeAsync(
            code,
            CancellationToken.None
        );
        Assert.NotNull(response);
        Assert.Equal(harness.User.Id, response.UserId);
        Assert.Equal("User", response.Role);
    }

    [Fact]
    public async Task StartupSeedCreatesConfiguredSsoUserAndLoginWorks()
    {
        using var secret = SetSecret();
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var db = new CourseDbContext(
            new DbContextOptionsBuilder<CourseDbContext>()
                .UseSqlite(connection)
                .Options
        );
        await db.Database.EnsureCreatedAsync();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["PortfolioHubSso:AllowedSubject"] = "TestUser",
                ["Jwt:Key"] = "unit-test-jwt-signing-key-not-for-production",
                ["Jwt:Issuer"] = "CoursePlatform"
            })
            .Build();

        Assert.True(await DbSeeder.EnsurePortfolioHubSsoUserAsync(
            db,
            configuration
        ));
        var user = await db.Users.SingleAsync();
        Assert.Equal("testuser@courseplatform.local", user.Email);
        Assert.Equal("TestUser", user.Name);
        Assert.True(user.EmailConfirmed);
        Assert.False(await DbSeeder.EnsurePortfolioHubSsoUserAsync(
            db,
            configuration
        ));

        var authService = new AuthService(db, configuration, new TestEmailService());
        var ssoService = new PortfolioHubSsoService(
            db,
            authService,
            configuration,
            NullLogger<PortfolioHubSsoService>.Instance
        );
        var code = await ssoService.ConsumeTicketAsync(
            CreateTicket(),
            CancellationToken.None
        );
        Assert.NotNull(code);

        var response = await ssoService.ExchangeCodeAsync(
            code,
            CancellationToken.None
        );
        Assert.NotNull(response);
        Assert.Equal(user.Id, response.UserId);
        Assert.Equal("User", response.Role);
    }

    [Fact]
    public async Task StartupSeedCreatesConfirmedAccountWhenUnconfirmedTestUserExists()
    {
        using var secret = SetSecret();
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var db = new CourseDbContext(
            new DbContextOptionsBuilder<CourseDbContext>()
                .UseSqlite(connection)
                .Options
        );
        await db.Database.EnsureCreatedAsync();
        db.Users.Add(new User
        {
            Email = "testuser@courseplatform.local",
            Name = "TestUser",
            PasswordHash = "not-used-by-sso",
            EmailConfirmed = false
        });
        await db.SaveChangesAsync();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["PortfolioHubSso:AllowedSubject"] = "TestUser",
                ["Jwt:Key"] = "unit-test-jwt-signing-key-not-for-production",
                ["Jwt:Issuer"] = "CoursePlatform"
            })
            .Build();

        Assert.True(await DbSeeder.EnsurePortfolioHubSsoUserAsync(
            db,
            configuration
        ));
        var confirmedUser = await db.Users.SingleAsync(
            user => user.EmailConfirmed
        );
        Assert.Equal("TestUser", confirmedUser.Name);

        var authService = new AuthService(db, configuration, new TestEmailService());
        var ssoService = new PortfolioHubSsoService(
            db,
            authService,
            configuration,
            NullLogger<PortfolioHubSsoService>.Instance
        );
        var code = await ssoService.ConsumeTicketAsync(
            CreateTicket(),
            CancellationToken.None
        );
        Assert.NotNull(code);
    }

    [Fact]
    public async Task RejectsAmbiguousConfiguredTestUserName()
    {
        using var secret = SetSecret();
        await using var harness = await CreateHarnessAsync(
            userName: "TestUser",
            configureDemoEmail: false
        );
        harness.Db.Users.Add(new User
        {
            Email = "second-test-user@example.invalid",
            Name = "TestUser",
            PasswordHash = "not-used-by-sso",
            EmailConfirmed = true
        });
        await harness.Db.SaveChangesAsync();

        var code = await harness.Sso.ConsumeTicketAsync(
            CreateTicket(),
            CancellationToken.None
        );

        Assert.Null(code);
    }

    [Fact]
    public async Task RejectsReusedTicketId()
    {
        using var secret = SetSecret();
        await using var harness = await CreateHarnessAsync();
        var ticket = CreateTicket(ticketId: "same-ticket-id");

        var firstCode = await harness.Sso.ConsumeTicketAsync(
            ticket,
            CancellationToken.None
        );
        var secondCode = await harness.Sso.ConsumeTicketAsync(
            ticket,
            CancellationToken.None
        );

        Assert.NotNull(firstCode);
        Assert.Null(secondCode);
    }

    [Fact]
    public async Task ExchangeCodeCanOnlyBeUsedOnce()
    {
        using var secret = SetSecret();
        await using var harness = await CreateHarnessAsync();
        var code = await harness.Sso.ConsumeTicketAsync(
            CreateTicket(),
            CancellationToken.None
        );
        Assert.NotNull(code);

        Assert.NotNull(await harness.Sso.ExchangeCodeAsync(
            code,
            CancellationToken.None
        ));
        Assert.Null(await harness.Sso.ExchangeCodeAsync(
            code,
            CancellationToken.None
        ));
    }

    [Fact]
    public async Task HubPresenceTracksSsoLoginAndLogout()
    {
        using var secret = SetSecret();
        await using var harness = await CreateHarnessAsync();

        Assert.False(await harness.Sso.IsConfiguredUserOnlineAsync(
            CancellationToken.None
        ));

        var code = await harness.Sso.ConsumeTicketAsync(
            CreateTicket(),
            CancellationToken.None
        );
        Assert.NotNull(code);
        var auth = await harness.Sso.ExchangeCodeAsync(
            code,
            CancellationToken.None
        );
        Assert.NotNull(auth);
        Assert.True(await harness.Sso.IsConfiguredUserOnlineAsync(
            CancellationToken.None
        ));

        var tokenId = new JwtSecurityTokenHandler()
            .ReadJwtToken(auth.Token)
            .Id;
        Assert.False(string.IsNullOrWhiteSpace(tokenId));
        await harness.Sso.EndSessionAsync(tokenId, CancellationToken.None);

        Assert.False(await harness.Sso.IsConfiguredUserOnlineAsync(
            CancellationToken.None
        ));
    }

    [Fact]
    public async Task StatusEndpointRequiresHubSecretAndReturnsOfflineBeforeLogin()
    {
        using var secret = SetSecret();
        await using var harness = await CreateHarnessAsync();
        var controller = new PortfolioHubSsoController(
            harness.Sso,
            new ConfigurationBuilder().Build(),
            NullLogger<PortfolioHubSsoController>.Instance
        )
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };

        Assert.IsType<UnauthorizedResult>(
            await controller.Status(CancellationToken.None)
        );

        controller.HttpContext.Request.Headers.Authorization =
            $"Bearer {TestSecret}";
        var result = Assert.IsType<OkObjectResult>(
            await controller.Status(CancellationToken.None)
        );
        var status = Assert.IsType<PortfolioHubSsoStatusResponse>(result.Value);
        Assert.Equal("offline", status.Status);
        Assert.Equal("no-store", controller.Response.Headers.CacheControl);
    }

    [Fact]
    public async Task RejectsExpiredExchangeCode()
    {
        using var secret = SetSecret();
        await using var harness = await CreateHarnessAsync();
        const string expiredCode = "expired-test-code";
        harness.Db.SsoExchangeCodes.Add(new SsoExchangeCode
        {
            CodeHash = Hash(expiredCode),
            UserId = harness.User.Id,
            ExpiresAt = DateTime.UtcNow.AddSeconds(-1)
        });
        await harness.Db.SaveChangesAsync();

        var response = await harness.Sso.ExchangeCodeAsync(
            expiredCode,
            CancellationToken.None
        );

        Assert.Null(response);
    }

    private static async Task<Harness> CreateHarnessAsync(
        string userName = "Demo User",
        bool configureDemoEmail = true
    )
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<CourseDbContext>()
            .UseSqlite(connection)
            .Options;
        var db = new CourseDbContext(options);
        await db.Database.EnsureCreatedAsync();
        var user = new User
        {
            Email = "demo@courseplatform.local",
            Name = userName,
            PasswordHash = "not-used-by-sso",
            EmailConfirmed = true
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["PortfolioHubSso:AllowedSubject"] = "TestUser",
                ["Jwt:Key"] = "unit-test-jwt-signing-key-not-for-production",
                ["Jwt:Issuer"] = "CoursePlatform"
            })
            .Build();
        if (configureDemoEmail)
        {
            configuration["PortfolioHubSso:DemoUserEmail"] = user.Email;
        }

        var authService = new AuthService(db, configuration, new TestEmailService());
        var ssoService = new PortfolioHubSsoService(
            db,
            authService,
            configuration,
            NullLogger<PortfolioHubSsoService>.Instance
        );
        return new Harness(connection, db, user, ssoService);
    }

    private static string CreateTicket(
        string subject = "TestUser",
        string ticketId = "test-ticket-id",
        string issuer = "PortfolioHub",
        string audience = "course-platform",
        DateTimeOffset? issuedAt = null,
        DateTimeOffset? expiresAt = null,
        string? signingKey = null,
        bool numericDatesAsStrings = false
    )
    {
        var now = DateTimeOffset.UtcNow;
        var issuedAtSeconds = (issuedAt ?? now).ToUnixTimeSeconds();
        var expiresAtSeconds = (expiresAt ?? now.AddSeconds(60)).ToUnixTimeSeconds();
        var payload = new JwtPayload
        {
            ["iss"] = issuer,
            ["aud"] = audience,
            ["sub"] = subject,
            ["jti"] = ticketId,
            ["iat"] = numericDatesAsStrings
                ? issuedAtSeconds.ToString(CultureInfo.InvariantCulture)
                : issuedAtSeconds,
            ["exp"] = numericDatesAsStrings
                ? expiresAtSeconds.ToString(CultureInfo.InvariantCulture)
                : expiresAtSeconds
        };
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(signingKey ?? TestSecret)
        );
        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );
        return new JwtSecurityTokenHandler().WriteToken(
            new JwtSecurityToken(new JwtHeader(credentials), payload)
        );
    }

    private static string Hash(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));

    private static IDisposable SetSecret()
    {
        var previous = Environment.GetEnvironmentVariable(
            "PORTFOLIO_HUB_SSO_SECRET"
        );
        Environment.SetEnvironmentVariable(
            "PORTFOLIO_HUB_SSO_SECRET",
            TestSecret
        );
        return new RestoreEnvironmentVariable(
            "PORTFOLIO_HUB_SSO_SECRET",
            previous
        );
    }

    private sealed class Harness(
        SqliteConnection connection,
        CourseDbContext db,
        User user,
        PortfolioHubSsoService sso
    ) : IAsyncDisposable
    {
        public CourseDbContext Db { get; } = db;

        public User User { get; } = user;

        public PortfolioHubSsoService Sso { get; } = sso;

        public async ValueTask DisposeAsync()
        {
            await Db.DisposeAsync();
            await connection.DisposeAsync();
        }
    }

    private sealed class TestEmailService : IEmailService
    {
        public bool IsConfigured => false;

        public Task SendAsync(
            string recipient,
            string subject,
            string htmlBody,
            CancellationToken cancellationToken
        ) => Task.CompletedTask;
    }

    private sealed class RestoreEnvironmentVariable(
        string name,
        string? value
    ) : IDisposable
    {
        public void Dispose() =>
            Environment.SetEnvironmentVariable(name, value);
    }
}
