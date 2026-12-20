namespace BusinessFlow.Application.Customers.Commands;

public sealed record UpdateCustomerCommand(
    Guid CustomerId,
    string Name,
    string Email);