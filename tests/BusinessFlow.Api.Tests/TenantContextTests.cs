
using System.Security.Claims;
using BusinessFlow.Api.Services;
using Microsoft.AspNetCore.Http;

namespace BusinessFlow.Api.Tests;

public class TenantContextTests
{
    [Fact]
    public void TenantId_ShouldReturnGuid_WhenValidTenantClaimExists()
    {
        // Arrange
        var expectedTenantId = Guid.NewGuid();
        var tenantContext = CreateTenantContext(
            expectedTenantId.ToString());

        // Act
        var actualTenantId = tenantContext.TenantId;

        // Assert
        Assert.Equal(expectedTenantId, actualTenantId);
    }

    [Fact]
    public void TenantId_ShouldReturnNull_WhenTenantClaimIsMissing()
    {
        // Arrange
        var tenantContext = CreateTenantContext();

        // Act
        var actualTenantId = tenantContext.TenantId;

        // Assert
        Assert.Null(actualTenantId);
    }

    [Theory]
    [InlineData("not-a-guid")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public void TenantId_ShouldReturnNull_WhenTenantClaimIsInvalid(
        string tenantClaimValue)
    {
        // Arrange
        var tenantContext = CreateTenantContext(tenantClaimValue);

        // Act
        var actualTenantId = tenantContext.TenantId;

        // Assert
        Assert.Null(actualTenantId);
    }

    [Fact]
    public void TenantId_ShouldReturnNull_WhenHttpContextIsNull()
    {
        // Arrange
        var tenantContext = new TenantContext(
            new HttpContextAccessor { HttpContext = null });

        // Act
        var actualTenantId = tenantContext.TenantId;

        // Assert
        Assert.Null(actualTenantId);
    }

    private static TenantContext CreateTenantContext(
        string? tenantClaimValue = null)
    {
        var context = new DefaultHttpContext();

        if (tenantClaimValue is not null)
        {
            context.User = new ClaimsPrincipal(
                new ClaimsIdentity(
                    [new Claim("tenant_id", tenantClaimValue)],
                    authenticationType: "Test"));
        }

        return new TenantContext(
            new HttpContextAccessor
            {
                HttpContext = context
            });
    }
}
