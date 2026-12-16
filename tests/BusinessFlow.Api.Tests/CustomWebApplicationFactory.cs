
using BusinessFlow.Application.Abstractions;
using BusinessFlow.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BusinessFlow.Api.Tests;

public sealed class CustomWebApplicationFactory(Guid? tenantId)
    : WebApplicationFactory<Program>
{
    private readonly string _databaseName =
        $"BusinessFlowTests_{Guid.NewGuid():N}";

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

            // Supply a test tenant context.
            services.RemoveAll<ITenantContext>();

            services.AddScoped<ITenantContext>(
                _ => new TestTenantContext(tenantId));
        });
    }

    private sealed class TestTenantContext(Guid? id)
        : ITenantContext
    {
        public Guid? TenantId { get; } = id;
    }
}
