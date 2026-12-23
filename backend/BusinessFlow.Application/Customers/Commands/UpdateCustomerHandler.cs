
using BusinessFlow.Application.Abstractions;

namespace BusinessFlow.Application.Customers.Commands;

public sealed class UpdateCustomerHandler(
    ICustomerRepository customerRepository,
    ITenantContext tenantContext)
{
    public async Task HandleAsync(
        UpdateCustomerCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var tenantId = tenantContext.TenantId;

        if (!tenantId.HasValue || tenantId.Value == Guid.Empty)
        {
            throw new TenantAuthorizationException(
                "A valid tenant context is required to update a customer.");
        }

        if (command.CustomerId == Guid.Empty)
        {
            throw new ArgumentException(
                "Customer ID is required.",
                nameof(command.CustomerId));
        }

        var customer = await customerRepository.GetByIdAsync(
            command.CustomerId,
            cancellationToken);

        if (customer is null || customer.TenantId != tenantId.Value)
        {
            throw new KeyNotFoundException(
                "Customer was not found.");
        }

        customer.Update(
            command.Name,
            command.Email);

        await customerRepository.SaveChangesAsync(
            cancellationToken);
    }
}
