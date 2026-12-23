using BusinessFlow.Application.Abstractions;
using BusinessFlow.Domain.Entities;

namespace BusinessFlow.Application.Customers.Commands;

public sealed class CreateCustomerHandler(
    ICustomerRepository customerRepository,
    ITenantContext tenantContext)
{
    public async Task<Guid> HandleAsync(
        CreateCustomerCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (!tenantContext.TenantId.HasValue ||
            tenantContext.TenantId.Value == Guid.Empty)
        {
            throw new TenantAuthorizationException(
                "A valid tenant context is required to create a customer.");
        }

        var customer = new Customer(
            tenantContext.TenantId.Value,
            command.Name,
            command.Email);

        await customerRepository.AddAsync(
            customer,
            cancellationToken);

        await customerRepository.SaveChangesAsync(
            cancellationToken);

        return customer.Id;
    }
}