
using BusinessFlow.Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace BusinessFlow.Infrastructure.Persistence;

public class BusinessFlowDbContextFactory
    : IDesignTimeDbContextFactory<BusinessFlowDbContext>
{
    public BusinessFlowDbContext CreateDbContext(string[] args)
    {
        var apiDirectory = Directory.GetCurrentDirectory();

        if (!File.Exists(
                Path.Combine(apiDirectory, "appsettings.Development.json")))
        {
            apiDirectory = Path.Combine(
                apiDirectory, "backend", "BusinessFlow.Api");
        }

        var configuration = new ConfigurationBuilder()
            .SetBasePath(apiDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: false)
            .AddEnvironmentVariables()
            .Build();

        var connectionString =
            configuration.GetConnectionString("BusinessFlowDatabase")
            ?? throw new InvalidOperationException(
                "BusinessFlow database connection string is missing.");

        var options = new DbContextOptionsBuilder<BusinessFlowDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new BusinessFlowDbContext(
            options,
            new DesignTimeTenantContext());
    }

    private sealed class DesignTimeTenantContext : ITenantContext
    {
        public Guid? TenantId => null;
    }
}
