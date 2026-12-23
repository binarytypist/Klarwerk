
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
        var (handler, repository) = CreateHandler(tenantId);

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
    public async Task HandleAsync_ShouldNormalizeEmail_WhenCreatingCustomer()
    {
        // Arrange
        var (handler, repository) = CreateHandler(Guid.NewGuid());

        var command = new CreateCustomerCommand(
            "Acme GmbH",
            "CONTACT@ACME.DE");

        // Act
        await handler.HandleAsync(command);

        // Assert
        var customer = Assert.Single(repository.Customers);

        Assert.Equal("contact@acme.de", customer.Email);
    }

    [Fact]
    public async Task HandleAsync_ShouldRejectCreation_WhenTenantContextIsMissing()
    {
        // Arrange
        var (handler, repository) = CreateHandler(null);

        var command = new CreateCustomerCommand(
            "Acme GmbH",
            "contact@acme.de");

        // Act
        var exception = await Assert.ThrowsAsync<TenantAuthorizationException>(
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
        var (handler, repository) = CreateHandler(Guid.Empty);

        var command = new CreateCustomerCommand(
            "Acme GmbH",
            "contact@acme.de");

        // Act
        var exception = await Assert.ThrowsAsync<TenantAuthorizationException>(
            () => handler.HandleAsync(command));

        // Assert
        Assert.Equal(
            "A valid tenant context is required to create a customer.",
            exception.Message);

        Assert.Empty(repository.Customers);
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
        var (handler, repository) = CreateHandler(Guid.NewGuid());

        var command = new CreateCustomerCommand(
            name!,
            "contact@acme.de");

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(command));

        // Assert
        Assert.Equal("name", exception.ParamName);
        Assert.Empty(repository.Customers);
        Assert.Equal(0, repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task HandleAsync_ShouldRejectNameExceedingMaximumLength()
    {
        // Arrange
        var (handler, repository) = CreateHandler(Guid.NewGuid());

        var command = new CreateCustomerCommand(
            new string('A', 201),
            "contact@acme.de");

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(command));

        // Assert
        Assert.Equal("name", exception.ParamName);
        Assert.Empty(repository.Customers);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task HandleAsync_ShouldRejectInvalidEmail(string? email)
    {
        // Arrange
        var (handler, repository) = CreateHandler(Guid.NewGuid());

        var command = new CreateCustomerCommand(
            "Acme GmbH",
            email!);

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(command));

        // Assert
        Assert.Equal("email", exception.ParamName);
        Assert.Empty(repository.Customers);
        Assert.Equal(0, repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task HandleAsync_ShouldRejectEmailExceedingMaximumLength()
    {
        // Arrange
        var (handler, repository) = CreateHandler(Guid.NewGuid());

        var command = new CreateCustomerCommand(
            "Acme GmbH",
            new string('a', 321));

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(command));

        // Assert
        Assert.Equal("email", exception.ParamName);
        Assert.Empty(repository.Customers);
    }

    [Fact]
    public async Task HandleAsync_ShouldPassCancellationTokenToRepository()
    {
        // Arrange
        var (handler, repository) = CreateHandler(Guid.NewGuid());
        using var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        var command = new CreateCustomerCommand(
            "Acme GmbH",
            "contact@acme.de");

        // Act
        await handler.HandleAsync(command, cancellationToken);

        // Assert
        Assert.Equal(cancellationToken, repository.AddCancellationToken);
        Assert.Equal(cancellationToken, repository.SaveCancellationToken);
    }

    private static (
        CreateCustomerHandler Handler,
        FakeCustomerRepository Repository)
        CreateHandler(Guid? tenantId)
    {
        var repository = new FakeCustomerRepository();

        var handler = new CreateCustomerHandler(
            repository,
            new FakeTenantContext(tenantId));

        return (handler, repository);
    }

    private sealed class FakeTenantContext(Guid? tenantId)
        : ITenantContext
    {
        public Guid? TenantId { get; } = tenantId;
    }

    private sealed class FakeCustomerRepository : ICustomerRepository
    {
        public List<Customer> Customers { get; } = [];

        public int SaveChangesCallCount { get; private set; }

        public CancellationToken AddCancellationToken { get; private set; }

        public CancellationToken SaveCancellationToken { get; private set; }

        public Task AddAsync(
            Customer customer,
            CancellationToken cancellationToken = default)
        {
            AddCancellationToken = cancellationToken;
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
            SaveCancellationToken = cancellationToken;
            SaveChangesCallCount++;

            return Task.CompletedTask;
        }
    }
}
