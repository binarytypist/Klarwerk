using BusinessFlow.Application.Abstractions;
using BusinessFlow.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessFlow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services)
    {
        services.AddScoped<ICustomerRepository, CustomerRepository>();

        return services;
    }
}