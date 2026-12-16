
using System.Net;
using System.Net.Http.Json;
using BusinessFlow.Domain.Entities;
using BusinessFlow.Infrastructure.Persistence;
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
}
