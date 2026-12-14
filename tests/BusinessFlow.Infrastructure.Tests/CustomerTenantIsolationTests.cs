
using BusinessFlow.Application.Abstractions;
using BusinessFlow.Domain.Entities;
using BusinessFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessFlow.Infrastructure.Tests;

public class CustomerTenantIsolationTests
{
    [Fact]
    public async Task SaveChangesAsync_ShouldRejectCustomer_WhenTenantContextIsMissing()
    {
        // Arrange
        var tenantId = Guid.NewGuid();

        await using var dbContext = CreateDbContext(null);

        dbContext.Customers.Add(
            new Customer(tenantId, "Customer A", "a@example.com"));

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => dbContext.SaveChangesAsync());

        // Assert
        Assert.Contains("tenant context is required", exception.Message);
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldRejectCustomer_WhenTenantDoesNotMatch()
    {
        // Arrange
        var currentTenantId = Guid.NewGuid();
        var anotherTenantId = Guid.NewGuid();

        await using var dbContext = CreateDbContext(currentTenantId);

        dbContext.Customers.Add(
            new Customer(anotherTenantId, "Customer B", "b@example.com"));

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => dbContext.SaveChangesAsync());

        // Assert
        Assert.Contains("another tenant", exception.Message);
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldAllowCustomer_WhenTenantMatches()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        await using var dbContext = CreateDbContext(tenantId);

        var customer = new Customer(
            tenantId, "Customer A", "a@example.com");

        dbContext.Customers.Add(customer);

        // Act
        var result = await dbContext.SaveChangesAsync();

        // Assert
        Assert.Equal(1, result);

        var savedCustomer = await dbContext.Customers
            .AsNoTracking()
            .SingleAsync();

        Assert.Equal(customer.Id, savedCustomer.Id);
        Assert.Equal(tenantId, savedCustomer.TenantId);
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldRejectUpdate_WhenPersistedCustomerBelongsToAnotherTenant()
    {
        // Arrange
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var databaseName = Guid.NewGuid().ToString();

        var customerId = await SeedCustomerAsync(
            tenantA,
            databaseName,
            "Customer A",
            "a@example.com");

        await using var tenantBDb = CreateDbContext(tenantB, databaseName);

        var customer = await tenantBDb.Customers
            .IgnoreQueryFilters()
            .SingleAsync(x => x.Id == customerId);

        tenantBDb.Entry(customer).State = EntityState.Modified;

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => tenantBDb.SaveChangesAsync());

        // Assert
        Assert.Contains("another tenant", exception.Message);
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldRejectDelete_WhenPersistedCustomerBelongsToAnotherTenant()
    {
        // Arrange
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var databaseName = Guid.NewGuid().ToString();

        var customerId = await SeedCustomerAsync(
            tenantA,
            databaseName,
            "Customer A",
            "a@example.com");

        await using var tenantBDb = CreateDbContext(tenantB, databaseName);

        var customer = await tenantBDb.Customers
            .IgnoreQueryFilters()
            .SingleAsync(x => x.Id == customerId);

        tenantBDb.Customers.Remove(customer);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => tenantBDb.SaveChangesAsync());

        // Assert
        Assert.Contains("another tenant", exception.Message);
    }

    [Fact]
    public async Task Customers_ShouldOnlyReturnCustomersBelongingToCurrentTenant()
    {
        // Arrange
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var databaseName = Guid.NewGuid().ToString();

        await SeedCustomerAsync(
            tenantA, databaseName, "Customer A", "a@example.com");

        await SeedCustomerAsync(
            tenantB, databaseName, "Customer B", "b@example.com");

        // Act
        await using var tenantAQuery = CreateDbContext(tenantA, databaseName);
        await using var tenantBQuery = CreateDbContext(tenantB, databaseName);

        var customersForA = await tenantAQuery.Customers
            .AsNoTracking()
            .ToListAsync();

        var customersForB = await tenantBQuery.Customers
            .AsNoTracking()
            .ToListAsync();

        // Assert
        var customerA = Assert.Single(customersForA);
        var customerB = Assert.Single(customersForB);

        Assert.Equal("Customer A", customerA.Name);
        Assert.Equal(tenantA, customerA.TenantId);

        Assert.Equal("Customer B", customerB.Name);
        Assert.Equal(tenantB, customerB.TenantId);
    }

    private static async Task<Guid> SeedCustomerAsync(
        Guid tenantId,
        string databaseName,
        string name,
        string email)
    {
        await using var dbContext = CreateDbContext(tenantId, databaseName);

        var customer = new Customer(tenantId, name, email);

        dbContext.Customers.Add(customer);
        await dbContext.SaveChangesAsync();

        return customer.Id;
    }

    private static BusinessFlowDbContext CreateDbContext(
        Guid? tenantId,
        string? databaseName = null)
    {
        var options = new DbContextOptionsBuilder<BusinessFlowDbContext>()
            .UseInMemoryDatabase(databaseName ?? Guid.NewGuid().ToString())
            .Options;

        return new BusinessFlowDbContext(
            options,
            new TestTenantContext(tenantId));
    }

    private sealed class TestTenantContext(Guid? tenantId) : ITenantContext
    {
        public Guid? TenantId => tenantId;
    }
}
