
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
        var tenantId = Guid.NewGuid();
        await using var dbContext = CreateDbContext(null);

        dbContext.Customers.Add(
            new Customer(tenantId, "Customer A", "a@example.com"));

        var exception = await Assert.ThrowsAsync<TenantAuthorizationException>(
            () => dbContext.SaveChangesAsync());

        Assert.Contains("tenant context is required", exception.Message);
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldRejectCustomer_WhenTenantDoesNotMatch()
    {
        var currentTenantId = Guid.NewGuid();
        var anotherTenantId = Guid.NewGuid();

        await using var dbContext = CreateDbContext(currentTenantId);

        dbContext.Customers.Add(
            new Customer(anotherTenantId, "Customer B", "b@example.com"));

        var exception = await Assert.ThrowsAsync<TenantAuthorizationException>(
            () => dbContext.SaveChangesAsync());

        Assert.Contains("another tenant", exception.Message);
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldAllowCustomer_WhenTenantMatches()
    {
        var tenantId = Guid.NewGuid();
        await using var dbContext = CreateDbContext(tenantId);

        var customer = new Customer(
            tenantId, "Customer A", "a@example.com");

        dbContext.Customers.Add(customer);

        var result = await dbContext.SaveChangesAsync();

        Assert.Equal(1, result);
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldRejectUpdate_WhenCustomerBelongsToAnotherTenant()
    {
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();

        await using var dbContext = CreateDbContext(tenantB);

        var customer = new Customer(
            tenantA, "Customer A", "a@example.com");

        dbContext.Customers.Attach(customer);
        dbContext.Entry(customer).State = EntityState.Modified;

        var exception = await Assert.ThrowsAsync<TenantAuthorizationException>(
            () => dbContext.SaveChangesAsync());

        Assert.Contains("another tenant", exception.Message);
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldRejectDelete_WhenCustomerBelongsToAnotherTenant()
    {
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();

        await using var dbContext = CreateDbContext(tenantB);

        var customer = new Customer(
            tenantA, "Customer A", "a@example.com");

        dbContext.Customers.Attach(customer);
        dbContext.Entry(customer).State = EntityState.Deleted;

        var exception = await Assert.ThrowsAsync<TenantAuthorizationException>(
            () => dbContext.SaveChangesAsync());

        Assert.Contains("another tenant", exception.Message);
    }

    [Fact]
    public async Task Customers_ShouldOnlyReturnCustomersBelongingToCurrentTenant()
    {
        // Arrange: two tenants share the same database.
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var databaseName = Guid.NewGuid().ToString();

        await using (var tenantADb = CreateDbContext(tenantA, databaseName))
        {
            tenantADb.Customers.Add(
                new Customer(tenantA, "Customer A", "a@example.com"));

            await tenantADb.SaveChangesAsync();
        }

        await using (var tenantBDb = CreateDbContext(tenantB, databaseName))
        {
            tenantBDb.Customers.Add(
                new Customer(tenantB, "Customer B", "b@example.com"));

            await tenantBDb.SaveChangesAsync();
        }

        // Act: each tenant queries the same database.
        await using var tenantAQuery = CreateDbContext(tenantA, databaseName);
        await using var tenantBQuery = CreateDbContext(tenantB, databaseName);

        var customersForA = await tenantAQuery.Customers
            .AsNoTracking()
            .ToListAsync();

        var customersForB = await tenantBQuery.Customers
            .AsNoTracking()
            .ToListAsync();

        // Assert: each tenant sees only its own customer.
        var customerA = Assert.Single(customersForA);
        var customerB = Assert.Single(customersForB);

        Assert.Equal("Customer A", customerA.Name);
        Assert.Equal(tenantA, customerA.TenantId);

        Assert.Equal("Customer B", customerB.Name);
        Assert.Equal(tenantB, customerB.TenantId);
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
