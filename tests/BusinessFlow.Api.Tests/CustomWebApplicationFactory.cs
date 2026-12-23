
using System.Security.Claims;
using System.Text.Encodings.Web;
using BusinessFlow.Application.Abstractions;
using BusinessFlow.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BusinessFlow.Api.Tests;

public sealed class CustomWebApplicationFactory(Guid? tenantId)
    : WebApplicationFactory<Program>
{
    private readonly string _databaseName =
        $"BusinessFlowTests_{Guid.NewGuid():N}";

    internal BusinessFlowDbContext CreateDbContextForTenant(Guid? id)
    {
        var options = new DbContextOptionsBuilder<BusinessFlowDbContext>()
            .UseInMemoryDatabase(_databaseName)
            .Options;

        return new BusinessFlowDbContext(
            options,
            new TestTenantContext(id));
    }

    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Replace the production PostgreSQL registration.
            services.RemoveAll<BusinessFlowDbContext>();
            services.RemoveAll<DbContextOptions<BusinessFlowDbContext>>();
            services.RemoveAll<DbContextOptions>();
            services.RemoveAll<
                IDbContextOptionsConfiguration<BusinessFlowDbContext>>();

            services.AddDbContext<BusinessFlowDbContext>(options =>
                options.UseInMemoryDatabase(_databaseName));

            // Replace the production tenant context.
            services.RemoveAll<ITenantContext>();

            services.AddScoped<ITenantContext>(
                _ => new TestTenantContext(tenantId));

            // Replace Keycloak authentication with test authentication.
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = TestAuthHandler.Scheme;
                options.DefaultChallengeScheme = TestAuthHandler.Scheme;
                options.DefaultScheme = TestAuthHandler.Scheme;
            })
            .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                TestAuthHandler.Scheme,
                _ => { });
        });
    }

    private sealed class TestTenantContext(Guid? id)
        : ITenantContext
    {
        public Guid? TenantId { get; } = id;
    }
}

internal sealed class TestAuthHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(
        options,
        logger,
        encoder)
{
    public const string Scheme = "Test";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, "test-user"),
            new(ClaimTypes.Name, "BusinessFlow Test User")
        };

        var principal = new ClaimsPrincipal(
            new ClaimsIdentity(claims, Scheme));

        var ticket = new AuthenticationTicket(principal, Scheme);

        return Task.FromResult(
            AuthenticateResult.Success(ticket));
    }
}
