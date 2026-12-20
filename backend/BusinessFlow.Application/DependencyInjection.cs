using BusinessFlow.Application.Customers.Commands;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessFlow.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<CreateCustomerHandler>();
        services.AddScoped<UpdateCustomerHandler>();

        return services;
    }
}
