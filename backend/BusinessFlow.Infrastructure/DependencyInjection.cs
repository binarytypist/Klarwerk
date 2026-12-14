using BusinessFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessFlow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("BusinessFlowDatabase")
            ?? throw new InvalidOperationException(
                "BusinessFlow database connection string is missing.");

        services.AddDbContext<BusinessFlowDbContext>(options =>
            options.UseNpgsql(connectionString));

        return services;
    }
}