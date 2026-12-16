
using BusinessFlow.Application.Abstractions;
using BusinessFlow.Application.Customers.Commands;
using BusinessFlow.Domain.Entities;

namespace BusinessFlow.Application.Tests;

public class CreateCustomerHandlerTests
{
    [Fact]
    public async Task HandleAsync_ShouldCreateCustomer_WhenTenantContextIsValid()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var tenantContext = new FakeTenantContext(tenantId);
        var repository = new FakeCustomerRepository();

        var handler = new CreateCustomerHandler(
            repository,
            tenantContext);

        var command = new CreateCustomerCommand(
            "Acme GmbH",
            "contact@acme.de");

        // Act
        var customerId = await handler.HandleAsync(command);

        // Assert
        var customer = Assert.Single(repository.Customers);

        Assert.NotEqual(Guid.Empty, customerId);
        Assert.Equal(customerId, customer.Id);
        Assert.Equal(tenantId, customer.TenantId);
        Assert.Equal("Acme GmbH", customer.Name);
        Assert.Equal("contact@acme.de", customer.Email);
        Assert.Equal(1, repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task HandleAsync_ShouldRejectCreation_WhenTenantContextIsMissing()
    {
        // Arrange
        var tenantContext = new FakeTenantContext(null);
        var repository = new FakeCustomerRepository();

        var handler = new CreateCustomerHandler(
            repository,
            tenantContext);

        var command = new CreateCustomerCommand(
            "Acme GmbH",
            "contact@acme.de");

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.HandleAsync(command));

        // Assert
        Assert.Equal(
            "A valid tenant context is required to create a customer.",
            exception.Message);

        Assert.Empty(repository.Customers);
        Assert.Equal(0, repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task HandleAsync_ShouldRejectCreation_WhenTenantIdIsEmpty()
    {
        // Arrange
        var tenantContext = new FakeTenantContext(Guid.Empty);
        var repository = new FakeCustomerRepository();

        var handler = new CreateCustomerHandler(
            repository,
            tenantContext);

        var command = new CreateCustomerCommand(
            "Acme GmbH",
            "contact@acme.de");

        // Act
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.HandleAsync(command));

        // Assert
        Assert.Empty(repository.Customers);
        Assert.Equal(0, repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task HandleAsync_ShouldRejectInvalidCustomerData()
    {
        // Arrange
        var tenantContext = new FakeTenantContext(Guid.NewGuid());
        var repository = new FakeCustomerRepository();

        var handler = new CreateCustomerHandler(
            repository,
            tenantContext);

        var command = new CreateCustomerCommand(
            "",
            "contact@acme.de");

        // Act
        await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(command));

        // Assert
        Assert.Empty(repository.Customers);
        Assert.Equal(0, repository.SaveChangesCallCount);
    }

    private sealed class FakeTenantContext(Guid? tenantId)
        : ITenantContext
    {
        public Guid? TenantId { get; } = tenantId;
    }

    private sealed class FakeCustomerRepository
        : ICustomerRepository
    {
        public List<Customer> Customers { get; } = [];

        public int SaveChangesCallCount { get; private set; }

        public Task AddAsync(
            Customer customer,
            CancellationToken cancellationToken = default)
        {
            Customers.Add(customer);
            return Task.CompletedTask;
        }

        public Task<Customer?> GetByIdAsync(
            Guid customerId,
            CancellationToken cancellationToken = default)
        {
            var customer = Customers.FirstOrDefault(
                x => x.Id == customerId);

            return Task.FromResult(customer);
        }

        public Task<IReadOnlyList<Customer>> GetAllAsync(
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            IReadOnlyList<Customer> result = Customers;

            return Task.FromResult(result);
        }

        public Task SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            SaveChangesCallCount++;
            return Task.CompletedTask;
        }
    }
}
