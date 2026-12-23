
using BusinessFlow.Application.Abstractions;
using BusinessFlow.Application.Customers.Commands;
using BusinessFlow.Domain.Entities;

namespace BusinessFlow.Application.Tests;

public class UpdateCustomerHandlerTests
{
    [Fact]
    public async Task HandleAsync_ShouldUpdateCustomer_WhenTenantContextIsValid()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var existingCustomer = new Customer(
            tenantId,
            "Old Name",
            "old@acme.de");

        var (handler, repository) = CreateHandler(
            tenantId,
            existingCustomer);

        var command = new UpdateCustomerCommand(
            existingCustomer.Id,
            "New Name",
            "new@acme.de");

        // Act
        await handler.HandleAsync(command);

        // Assert
        Assert.Equal("New Name", existingCustomer.Name);
        Assert.Equal("new@acme.de", existingCustomer.Email);
        Assert.Equal(tenantId, existingCustomer.TenantId);
        Assert.Equal(1, repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task HandleAsync_ShouldNormalizeEmail_WhenUpdatingCustomer()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var customer = new Customer(
            tenantId,
            "Acme GmbH",
            "old@acme.de");

        var (handler, _) = CreateHandler(tenantId, customer);

        var command = new UpdateCustomerCommand(
            customer.Id,
            "Acme GmbH",
            "  CONTACT@ACME.DE  ");

        // Act
        await handler.HandleAsync(command);

        // Assert
        Assert.Equal("contact@acme.de", customer.Email);
    }

    [Fact]
    public async Task HandleAsync_ShouldRejectUpdate_WhenTenantContextIsMissing()
    {
        // Arrange
        var customer = new Customer(
            Guid.NewGuid(),
            "Acme GmbH",
            "contact@acme.de");

        var (handler, repository) = CreateHandler(null, customer);

        var command = new UpdateCustomerCommand(
            customer.Id,
            "New Name",
            "new@acme.de");

        // Act
        var exception = await Assert.ThrowsAsync<TenantAuthorizationException>(
            () => handler.HandleAsync(command));

        // Assert
        Assert.Equal(
            "A valid tenant context is required to update a customer.",
            exception.Message);

        Assert.Equal("Acme GmbH", customer.Name);
        Assert.Equal(0, repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task HandleAsync_ShouldRejectUpdate_WhenTenantIdIsEmpty()
    {
        // Arrange
        var customer = new Customer(
            Guid.NewGuid(),
            "Acme GmbH",
            "contact@acme.de");

        var (handler, repository) = CreateHandler(Guid.Empty, customer);

        var command = new UpdateCustomerCommand(
            customer.Id,
            "New Name",
            "new@acme.de");

        // Act
        var exception = await Assert.ThrowsAsync<TenantAuthorizationException>(
            () => handler.HandleAsync(command));

        // Assert
        Assert.Equal(
            "A valid tenant context is required to update a customer.",
            exception.Message);

        Assert.Equal(0, repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task HandleAsync_ShouldRejectUpdate_WhenCustomerIdIsEmpty()
    {
        // Arrange
        var (handler, repository) = CreateHandler(Guid.NewGuid());

        var command = new UpdateCustomerCommand(
            Guid.Empty,
            "New Name",
            "new@acme.de");

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(command));

        // Assert
        Assert.Equal("CustomerId", exception.ParamName);
        Assert.Equal(0, repository.GetByIdCallCount);
        Assert.Equal(0, repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowNotFound_WhenCustomerDoesNotExist()
    {
        // Arrange
        var (handler, repository) = CreateHandler(Guid.NewGuid());

        var command = new UpdateCustomerCommand(
            Guid.NewGuid(),
            "New Name",
            "new@acme.de");

        // Act
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.HandleAsync(command));

        // Assert
        Assert.Equal("Customer was not found.", exception.Message);
        Assert.Equal(1, repository.GetByIdCallCount);
        Assert.Equal(0, repository.SaveChangesCallCount);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task HandleAsync_ShouldRejectInvalidName(string? name)
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var customer = new Customer(
            tenantId,
            "Acme GmbH",
            "contact@acme.de");

        var (handler, repository) = CreateHandler(tenantId, customer);

        var command = new UpdateCustomerCommand(
            customer.Id,
            name!,
            "new@acme.de");

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(command));

        // Assert
        Assert.Equal("name", exception.ParamName);
        Assert.Equal("Acme GmbH", customer.Name);
        Assert.Equal(0, repository.SaveChangesCallCount);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task HandleAsync_ShouldRejectInvalidEmail(string? email)
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var customer = new Customer(
            tenantId,
            "Acme GmbH",
            "contact@acme.de");

        var (handler, repository) = CreateHandler(tenantId, customer);

        var command = new UpdateCustomerCommand(
            customer.Id,
            "New Name",
            email!);

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(command));

        // Assert
        Assert.Equal("email", exception.ParamName);
        Assert.Equal("Acme GmbH", customer.Name);
        Assert.Equal(0, repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task HandleAsync_ShouldPassCancellationTokenToRepository()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var customer = new Customer(
            tenantId,
            "Acme GmbH",
            "contact@acme.de");

        var (handler, repository) = CreateHandler(tenantId, customer);

        using var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        var command = new UpdateCustomerCommand(
            customer.Id,
            "New Name",
            "new@acme.de");

        // Act
        await handler.HandleAsync(command, cancellationToken);

        // Assert
        Assert.Equal(cancellationToken, repository.GetByIdCancellationToken);
        Assert.Equal(cancellationToken, repository.SaveCancellationToken);
    }

    private static (
        UpdateCustomerHandler Handler,
        FakeCustomerRepository Repository)
        CreateHandler(Guid? tenantId, Customer? customer = null)
    {
        var repository = new FakeCustomerRepository(customer);

        var handler = new UpdateCustomerHandler(
            repository,
            new FakeTenantContext(tenantId));

        return (handler, repository);
    }

    private sealed class FakeTenantContext(Guid? tenantId)
        : ITenantContext
    {
        public Guid? TenantId { get; } = tenantId;
    }

    private sealed class FakeCustomerRepository(Customer? customer)
        : ICustomerRepository
    {
        public int GetByIdCallCount { get; private set; }

        public int SaveChangesCallCount { get; private set; }

        public CancellationToken GetByIdCancellationToken { get; private set; }

        public CancellationToken SaveCancellationToken { get; private set; }

        public Task AddAsync(
            Customer customer,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<Customer?> GetByIdAsync(
            Guid customerId,
            CancellationToken cancellationToken = default)
        {
            GetByIdCallCount++;
            GetByIdCancellationToken = cancellationToken;

            return Task.FromResult(
                customer?.Id == customerId ? customer : null);
        }

        public Task<IReadOnlyList<Customer>> GetAllAsync(
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            SaveCancellationToken = cancellationToken;
            SaveChangesCallCount++;

            return Task.CompletedTask;
        }
    }


[Fact]
public async Task HandleAsync_ShouldRejectNameExceedingMaximumLength()
{
    // Arrange
    var tenantId = Guid.NewGuid();
    var customer = new Customer(
        tenantId,
        "Acme GmbH",
        "contact@acme.de");

    var (handler, repository) = CreateHandler(tenantId, customer);

    var command = new UpdateCustomerCommand(
        customer.Id,
        new string('A', 201),
        "new@acme.de");

    // Act
    var exception = await Assert.ThrowsAsync<ArgumentException>(
        () => handler.HandleAsync(command));

    // Assert
    Assert.Equal("name", exception.ParamName);
    Assert.Equal("Acme GmbH", customer.Name);
    Assert.Equal(0, repository.SaveChangesCallCount);
}

[Fact]
public async Task HandleAsync_ShouldRejectEmailExceedingMaximumLength()
{
    // Arrange
    var tenantId = Guid.NewGuid();
    var customer = new Customer(
        tenantId,
        "Acme GmbH",
        "contact@acme.de");

    var (handler, repository) = CreateHandler(tenantId, customer);

    var command = new UpdateCustomerCommand(
        customer.Id,
        "Updated Name",
        new string('a', 321));

    // Act
    var exception = await Assert.ThrowsAsync<ArgumentException>(
        () => handler.HandleAsync(command));

    // Assert
    Assert.Equal("email", exception.ParamName);
    Assert.Equal("Acme GmbH", customer.Name);
    Assert.Equal("contact@acme.de", customer.Email);
    Assert.Equal(0, repository.SaveChangesCallCount);
}


[Fact]
public async Task HandleAsync_ShouldThrowNotFound_WhenCustomerBelongsToAnotherTenant()
{
    // Arrange
    var tenantA = Guid.NewGuid();
    var tenantB = Guid.NewGuid();

    var customer = new Customer(
        tenantA,
        "Acme GmbH",
        "contact@acme.de");

    var (handler, repository) = CreateHandler(tenantB, customer);

    var command = new UpdateCustomerCommand(
        customer.Id,
        "Updated Name",
        "updated@acme.de");

    // Act
    var exception = await Assert.ThrowsAsync<KeyNotFoundException>(
        () => handler.HandleAsync(command));

    // Assert
    Assert.Equal("Customer was not found.", exception.Message);
    Assert.Equal("Acme GmbH", customer.Name);
    Assert.Equal("contact@acme.de", customer.Email);
    Assert.Equal(0, repository.SaveChangesCallCount);
}

[Fact]
public async Task HandleAsync_ShouldRejectNullCommand()
{
    // Arrange
    var (handler, repository) = CreateHandler(Guid.NewGuid());

    // Act
    var exception = await Assert.ThrowsAsync<ArgumentNullException>(
        () => handler.HandleAsync(null!));

    // Assert
    Assert.Equal("command", exception.ParamName);
    Assert.Equal(0, repository.GetByIdCallCount);
    Assert.Equal(0, repository.SaveChangesCallCount);
}

}
