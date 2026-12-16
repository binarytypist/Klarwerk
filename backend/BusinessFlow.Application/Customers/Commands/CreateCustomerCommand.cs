namespace BusinessFlow.Application.Customers.Commands;

public sealed record CreateCustomerCommand(
    string Name,
    string Email);