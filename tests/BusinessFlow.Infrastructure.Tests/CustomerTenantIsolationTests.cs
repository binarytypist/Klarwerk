
using BusinessFlow.Application.Abstractions;
using BusinessFlow.Application.Exceptions;
using BusinessFlow.Domain.Entities;
using BusinessFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessFlow.Infrastructure.Tests;

public class CustomerTenantIsolationTests
{
    [Fact]
    public async Task SaveChangesAsync_ShouldRejectCustomer_WhenTenantContextIsMissing()
    {
        await using var db = CreateDbContext(null);

        db.Customers.Add(
            new Customer(Guid.NewGuid(), "Customer A", "a@example.com"));

        await Assert.ThrowsAsync<TenantViolationException>(
            () => db.SaveChangesAsync());
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldRejectCustomer_WhenTenantDoesNotMatch()
    {
        await using var db = CreateDbContext(Guid.NewGuid());

        db.Customers.Add(
            new Customer(Guid.NewGuid(), "Customer B", "b@example.com"));

        await Assert.ThrowsAsync<TenantViolationException>(
            () => db.SaveChangesAsync());
    }

    [Fact]
    public void SaveChanges_ShouldRejectCustomer_WhenTenantDoesNotMatch()
    {
        using var db = CreateDbContext(Guid.NewGuid());

        db.Customers.Add(
            new Customer(Guid.NewGuid(), "Customer B", "b@example.com"));

        Assert.Throws<TenantViolationException>(
            () => db.SaveChanges());
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldPersistCustomer_WhenTenantMatches()
    {
        var tenantId = Guid.NewGuid();
        var databaseName = CreateDatabaseName();

        Guid customerId;

        await using (var db = CreateDbContext(tenantId, databaseName))
        {
            var customer = new Customer(
                tenantId,
                "Customer A",
                "a@example.com");

            db.Customers.Add(customer);

            var result = await db.SaveChangesAsync();

            Assert.Equal(1, result);
            customerId = customer.Id;
        }

        await using var verificationDb =
            CreateDbContext(tenantId, databaseName);

        var persistedCustomer = await verificationDb.Customers
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == customerId);

        Assert.NotNull(persistedCustomer);
        Assert.Equal("Customer A", persistedCustomer.Name);
        Assert.Equal("a@example.com", persistedCustomer.Email);
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldRejectUpdate_WhenCustomerBelongsToAnotherTenant()
    {
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var databaseName = CreateDatabaseName();

        var customerId = await SeedCustomerAsync(tenantA, databaseName);

        await using var db = CreateDbContext(tenantB, databaseName);

        var customer = await db.Customers
            .IgnoreQueryFilters()
            .SingleAsync(x => x.Id == customerId);

        db.Entry(customer).State = EntityState.Modified;

        await Assert.ThrowsAsync<TenantViolationException>(
            () => db.SaveChangesAsync());
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldRejectTenantOwnershipChange()
    {
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var databaseName = CreateDatabaseName();

        var customerId = await SeedCustomerAsync(tenantA, databaseName);

        await using var db = CreateDbContext(tenantA, databaseName);

        var customer = await db.Customers
            .SingleAsync(x => x.Id == customerId);

        db.Entry(customer)
            .Property(x => x.TenantId)
            .CurrentValue = tenantB;

        var exception = await Assert.ThrowsAsync<TenantViolationException>(
            () => db.SaveChangesAsync());

        Assert.Contains("tenant", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldRejectDelete_WhenCustomerBelongsToAnotherTenant()
    {
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var databaseName = CreateDatabaseName();

        var customerId = await SeedCustomerAsync(tenantA, databaseName);

        await using var db = CreateDbContext(tenantB, databaseName);

        var customer = await db.Customers
            .IgnoreQueryFilters()
            .SingleAsync(x => x.Id == customerId);

        db.Customers.Remove(customer);

        await Assert.ThrowsAsync<TenantViolationException>(
            () => db.SaveChangesAsync());
    }

    [Fact]
    public async Task Query_ShouldReturnNothing_WhenTenantContextIsMissing()
    {
        var tenantId = Guid.NewGuid();
        var databaseName = CreateDatabaseName();

        await SeedCustomerAsync(tenantId, databaseName);

        await using var db = CreateDbContext(null, databaseName);

        var customers = await db.Customers
            .AsNoTracking()
            .ToListAsync();

        Assert.Empty(customers);
    }

    [Fact]
    public async Task Query_ShouldNotFindCustomer_WhenCustomerBelongsToAnotherTenant()
    {
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var databaseName = CreateDatabaseName();

        var customerId = await SeedCustomerAsync(tenantA, databaseName);

        await using var db = CreateDbContext(tenantB, databaseName);

        var customer = await db.Customers
            .FirstOrDefaultAsync(x => x.Id == customerId);

        Assert.Null(customer);
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldRejectEntireBatch_WhenOneCustomerBelongsToAnotherTenant()
    {
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var databaseName = CreateDatabaseName();

        await using (var db = CreateDbContext(tenantA, databaseName))
        {
            db.Customers.Add(
                new Customer(tenantA, "Valid Customer", "valid@example.com"));

            db.Customers.Add(
                new Customer(tenantB, "Invalid Customer", "invalid@example.com"));

            await Assert.ThrowsAsync<TenantViolationException>(
                () => db.SaveChangesAsync());
        }

        await using var verificationDb =
            CreateDbContext(tenantA, databaseName);

        var customers = await verificationDb.Customers
            .AsNoTracking()
            .ToListAsync();

        Assert.Empty(customers);
    }

    [Fact]
    public async Task Query_ShouldOnlyReturnCustomersBelongingToCurrentTenant()
    {
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var databaseName = CreateDatabaseName();

        await SeedCustomerAsync(tenantA, databaseName);
        await SeedCustomerAsync(tenantB, databaseName);

        await using var db = CreateDbContext(tenantA, databaseName);

        var customers = await db.Customers
            .AsNoTracking()
            .ToListAsync();

        var customer = Assert.Single(customers);

        Assert.Equal(tenantA, customer.TenantId);
    }

    [Fact]
    public void Model_ShouldApplyQueryFilter_ToEveryTenantOwnedRootEntity()
    {
        using var db = CreateDbContext(Guid.NewGuid());

        var tenantOwnedRootEntities = db.Model
            .GetEntityTypes()
            .Where(entityType =>
                entityType.BaseType is null &&
                entityType.FindProperty(nameof(Customer.TenantId)) is not null)
            .ToList();

        Assert.NotEmpty(tenantOwnedRootEntities);

        Assert.All(
            tenantOwnedRootEntities,
            entityType =>
                Assert.NotEmpty(entityType.GetDeclaredQueryFilters()));
    }

    private static async Task<Guid> SeedCustomerAsync(
        Guid tenantId,
        string databaseName)
    {
        await using var db = CreateDbContext(tenantId, databaseName);

        var customer = new Customer(
            tenantId,
            $"Customer {Guid.NewGuid():N}",
            $"{Guid.NewGuid():N}@example.com");

        db.Customers.Add(customer);

        await db.SaveChangesAsync();

        return customer.Id;
    }

    private static BusinessFlowDbContext CreateDbContext(
        Guid? tenantId,
        string? databaseName = null)
    {
        var options = new DbContextOptionsBuilder<BusinessFlowDbContext>()
            .UseInMemoryDatabase(databaseName ?? CreateDatabaseName())
            .Options;

        return new BusinessFlowDbContext(
            options,
            new TestTenantContext(tenantId));
    }

    private static string CreateDatabaseName()
    {
        return Guid.NewGuid().ToString();
    }

    private sealed class TestTenantContext(Guid? tenantId)
        : ITenantContext
    {
        public Guid? TenantId { get; } = tenantId;
    }
}
