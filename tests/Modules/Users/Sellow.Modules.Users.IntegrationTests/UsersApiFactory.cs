using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Sellow.Modules.Users.Persistence;

namespace Sellow.Modules.Users.IntegrationTests;

public sealed class UsersApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string TestScheme = "UsersIntegrationTests";
    private readonly List<string> _testSubjects = [];

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        using var testConfiguration = new ConfigurationManager();
        testConfiguration
            .AddUserSecrets<UsersApiFactory>(optional: true)
            .AddEnvironmentVariables();

        var connectionString = testConfiguration.GetConnectionString("SellowUsersTests");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Set ConnectionStrings:SellowUsersTests in Users test project secrets " +
                "or through the ConnectionStrings__SellowUsersTests environment variable.");
        }

        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) =>
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Sellow"] = connectionString
            }));

        builder.ConfigureTestServices(services =>
        {
            services.AddAuthentication(TestScheme)
                .AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>(
                    TestScheme, _ => { });
        });
    }

    public async Task InitializeAsync()
    {
        await using var scope = Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<UsersDbContext>();

        if (db.Database.GetDbConnection().Database != "sellow_test")
        {
            throw new InvalidOperationException("Integration tests require the sellow_tests database.");
        }

        await db.Database.MigrateAsync();
    }

    internal HttpClient CreateClientForNewAccount()
    {
        var subject = $"test_{Guid.NewGuid():N}";
        _testSubjects.Add(subject);

        var client = CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(TestScheme, subject);

        return client;
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        try
        {
            if (_testSubjects.Count > 0)
            {
                await using var scope = Services.CreateAsyncScope();
                var db = scope.ServiceProvider.GetRequiredService<UsersDbContext>();
                var subjects = _testSubjects.ToArray();

                await db.Users
                    .Where(user => ((IEnumerable<string>)subjects).Contains(user.ExternalUid))
                    .ExecuteDeleteAsync();
            }
        }
        finally
        {
            await base.DisposeAsync();
        }
    }

    public sealed class TestAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!AuthenticationHeaderValue.TryParse(Request.Headers.Authorization, out var header)
                || header.Scheme != TestScheme
                || string.IsNullOrWhiteSpace(header.Parameter))
            {
                return Task.FromResult(AuthenticateResult.NoResult());
            }

            var subject = header.Parameter;
            var identity = new ClaimsIdentity(
                [new Claim("sub", subject), new Claim("email", $"{subject}@example.test")],
                TestScheme);

            var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), TestScheme);
            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}
