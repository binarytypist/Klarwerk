using System.Net;
using System.Net.Http.Json;
using BusinessFlow.Domain.Entities;
using BusinessFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessFlow.Api.Tests;

public class CustomerEndpointsTests
{
    [Fact]
    public async Task CreateCustomer_ShouldReturnCreated_AndCustomerShouldBeRetrievable()
    {
        // Arrange
        var tenant = new Tenant(
            "Integration Test Tenant",
            $"integration-{Guid.NewGuid():N}");

        using var factory = new CustomWebApplicationFactory(tenant.Id);
        using var client = factory.CreateClient();

        await SeedTenantAsync(factory, tenant);

        var command = new
        {
            Name = "Test Customer",
            Email = "customer@example.com"
        };

        // Act
        var createResponse = await client.PostAsJsonAsync(
            "/api/customers",
            command);

        // Assert: creation
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        // Act: retrieve customers
        var getResponse = await client.GetAsync(
            "/api/customers?page=1&pageSize=10");

        // Assert: retrieval
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var responseBody = await getResponse.Content.ReadAsStringAsync();

        Assert.Contains("Test Customer", responseBody);
        Assert.Contains("customer@example.com", responseBody);
    }

    [Fact]
    public async Task CreateCustomer_ShouldReturnForbidden_WhenTenantContextIsMissing()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory(null);
        using var client = factory.CreateClient();

        var command = new
        {
            Name = "Test Customer",
            Email = "customer@example.com"
        };

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/customers",
            command);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task GetCustomers_ShouldReturnForbidden_WhenTenantContextIsMissing()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory(null);
        using var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync(
            "/api/customers?page=1&pageSize=10");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CreateCustomer_ShouldReturnBadRequest_WhenCustomerDataIsInvalid()
    {
        // Arrange
        var tenant = new Tenant(
            "Integration Test Tenant",
            $"integration-{Guid.NewGuid():N}");

        using var factory = new CustomWebApplicationFactory(tenant.Id);
        using var client = factory.CreateClient();

        await SeedTenantAsync(factory, tenant);

        var command = new
        {
            Name = "",
            Email = "customer@example.com"
        };

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/customers",
            command);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateCustomer_ShouldReturnNoContent_AndPersistChanges()
    {
        // Arrange
        var tenant = new Tenant(
            "Integration Test Tenant",
            $"integration-{Guid.NewGuid():N}");

        using var factory = new CustomWebApplicationFactory(tenant.Id);
        using var client = factory.CreateClient();

        var customer = new Customer(
            tenant.Id,
            "Old Name",
            "old@example.com");

        await SeedTenantAsync(factory, tenant);
        await SeedCustomerAsync(factory, customer);

        var command = new
        {
            CustomerId = customer.Id,
            Name = "Updated Name",
            Email = "UPDATED@EXAMPLE.COM"
        };

        // Act
        var response = await client.PutAsJsonAsync(
            $"/api/customers/{customer.Id}",
            command);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        using var scope = factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<BusinessFlowDbContext>();

        var updatedCustomer = await dbContext.Customers
            .FirstAsync(x => x.Id == customer.Id);

        Assert.Equal("Updated Name", updatedCustomer.Name);
        Assert.Equal("updated@example.com", updatedCustomer.Email);
    }

    [Fact]
    public async Task UpdateCustomer_ShouldReturnForbidden_WhenTenantContextIsMissing()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory(null);
        using var client = factory.CreateClient();

        var customerId = Guid.NewGuid();

        var command = new
        {
            CustomerId = customerId,
            Name = "Updated Name",
            Email = "updated@example.com"
        };

        // Act
        var response = await client.PutAsJsonAsync(
            $"/api/customers/{customerId}",
            command);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task UpdateCustomer_ShouldReturnNotFound_WhenCustomerDoesNotExist()
    {
        // Arrange
        var tenant = new Tenant(
            "Integration Test Tenant",
            $"integration-{Guid.NewGuid():N}");

        using var factory = new CustomWebApplicationFactory(tenant.Id);
        using var client = factory.CreateClient();

        await SeedTenantAsync(factory, tenant);

        var customerId = Guid.NewGuid();

        var command = new
        {
            CustomerId = customerId,
            Name = "Updated Name",
            Email = "updated@example.com"
        };

        // Act
        var response = await client.PutAsJsonAsync(
            $"/api/customers/{customerId}",
            command);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdateCustomer_ShouldReturnBadRequest_WhenCustomerDataIsInvalid()
    {
        // Arrange
        var tenant = new Tenant(
            "Integration Test Tenant",
            $"integration-{Guid.NewGuid():N}");

        using var factory = new CustomWebApplicationFactory(tenant.Id);
        using var client = factory.CreateClient();

        var customer = new Customer(
            tenant.Id,
            "Existing Name",
            "existing@example.com");

        await SeedTenantAsync(factory, tenant);
        await SeedCustomerAsync(factory, customer);

        var command = new
        {
            CustomerId = customer.Id,
            Name = "",
            Email = "updated@example.com"
        };

        // Act
        var response = await client.PutAsJsonAsync(
            $"/api/customers/{customer.Id}",
            command);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateCustomer_ShouldReturnBadRequest_WhenRouteIdDoesNotMatchBodyId()
    {
        // Arrange
        var tenant = new Tenant(
            "Integration Test Tenant",
            $"integration-{Guid.NewGuid():N}");

        using var factory = new CustomWebApplicationFactory(tenant.Id);
        using var client = factory.CreateClient();

        await SeedTenantAsync(factory, tenant);

        var routeId = Guid.NewGuid();

        var command = new
        {
            CustomerId = Guid.NewGuid(),
            Name = "Updated Name",
            Email = "updated@example.com"
        };

        // Act
        var response = await client.PutAsJsonAsync(
            $"/api/customers/{routeId}",
            command);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateCustomer_ShouldReturnNotFound_WhenCustomerBelongsToAnotherTenant()
    {
        // Arrange
        var tenantA = new Tenant(
            "Tenant A",
            $"tenant-a-{Guid.NewGuid():N}");

        var tenantB = new Tenant(
            "Tenant B",
            $"tenant-b-{Guid.NewGuid():N}");

        // API client operates as Tenant B.
        using var factory = new CustomWebApplicationFactory(tenantB.Id);
        using var client = factory.CreateClient();

        var customer = new Customer(
            tenantA.Id,
            "Tenant A Customer",
            "customer@tenant-a.de");

        await SeedTenantAsync(factory, tenantA);
        await SeedTenantAsync(factory, tenantB);

        // Seed the customer using Tenant A's context.
        using (var seedContext = factory.CreateDbContextForTenant(tenantA.Id))
        {
            seedContext.Customers.Add(customer);
            await seedContext.SaveChangesAsync();
        }

        var command = new
        {
            CustomerId = customer.Id,
            Name = "Hacked Customer",
            Email = "hacked@example.com"
        };

        // Act: Tenant B attempts to update Tenant A's customer.
        var response = await client.PutAsJsonAsync(
            $"/api/customers/{customer.Id}",
            command);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        // Verify that Tenant A's customer remains unchanged.
        using var scope = factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<BusinessFlowDbContext>();

        var unchangedCustomer = await dbContext.Customers
            .IgnoreQueryFilters()
            .FirstAsync(x => x.Id == customer.Id);

        Assert.Equal("Tenant A Customer", unchangedCustomer.Name);
        Assert.Equal("customer@tenant-a.de", unchangedCustomer.Email);
    }

    [Fact]
    public async Task GetCustomers_ShouldReturnOnlyCurrentTenantCustomers()
    {
        // Arrange
        var tenantA = new Tenant(
            "Tenant A",
            $"tenant-a-{Guid.NewGuid():N}");

        var tenantB = new Tenant(
            "Tenant B",
            $"tenant-b-{Guid.NewGuid():N}");

        // API client operates as Tenant B.
        using var factory = new CustomWebApplicationFactory(tenantB.Id);
        using var client = factory.CreateClient();

        var tenantACustomer = new Customer(
            tenantA.Id,
            "Tenant A Customer",
            "customer@tenant-a.de");

        var tenantBCustomer = new Customer(
            tenantB.Id,
            "Tenant B Customer",
            "customer@tenant-b.de");

        await SeedTenantAsync(factory, tenantA);
        await SeedTenantAsync(factory, tenantB);

        // Seed Tenant A's customer using Tenant A's context.
        using (var seedContext = factory.CreateDbContextForTenant(tenantA.Id))
        {
            seedContext.Customers.Add(tenantACustomer);
            await seedContext.SaveChangesAsync();
        }

        await SeedCustomerAsync(factory, tenantBCustomer);

        // Act: Tenant B lists customers.
        var response = await client.GetAsync(
            "/api/customers?page=1&pageSize=10");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var responseBody = await response.Content.ReadAsStringAsync();

        Assert.Contains("customer@tenant-b.de", responseBody);
        Assert.DoesNotContain("customer@tenant-a.de", responseBody);
    }

    private static async Task SeedTenantAsync(
        CustomWebApplicationFactory factory,
        Tenant tenant)
    {
        using var scope = factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<BusinessFlowDbContext>();

        dbContext.Tenants.Add(tenant);

        await dbContext.SaveChangesAsync();
    }

    private static async Task SeedCustomerAsync(
        CustomWebApplicationFactory factory,
        Customer customer)
    {
        using var scope = factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<BusinessFlowDbContext>();

        dbContext.Customers.Add(customer);

        await dbContext.SaveChangesAsync();
    }
}
