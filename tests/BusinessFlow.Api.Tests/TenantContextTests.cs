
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
        var context = new DefaultHttpContext();

        context.User = new ClaimsPrincipal(
            new ClaimsIdentity(
            [
                new Claim("tenant_id", expectedTenantId.ToString())
            ],
            authenticationType: "Test"));

        var accessor = new HttpContextAccessor
        {
            HttpContext = context
        };

        var tenantContext = new TenantContext(accessor);

        // Act
        var actualTenantId = tenantContext.TenantId;

        // Assert
        Assert.Equal(expectedTenantId, actualTenantId);
    }

    [Fact]
    public void TenantId_ShouldReturnNull_WhenTenantClaimIsMissing()
    {
        // Arrange
        var context = new DefaultHttpContext();

        var accessor = new HttpContextAccessor
        {
            HttpContext = context
        };

        var tenantContext = new TenantContext(accessor);

        // Act
        var actualTenantId = tenantContext.TenantId;

        // Assert
        Assert.Null(actualTenantId);
    }

    [Theory]
    [InlineData("not-a-guid")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public void TenantId_ShouldReturnNull_WhenTenantClaimIsInvalid(
        string invalidTenantId)
    {
        // Arrange
        var context = new DefaultHttpContext();

        context.User = new ClaimsPrincipal(
            new ClaimsIdentity(
            [
                new Claim("tenant_id", invalidTenantId)
            ],
            authenticationType: "Test"));

        var accessor = new HttpContextAccessor
        {
            HttpContext = context
        };

        var tenantContext = new TenantContext(accessor);

        // Act
        var actualTenantId = tenantContext.TenantId;

        // Assert
        Assert.Null(actualTenantId);
    }

    [Fact]
    public void TenantId_ShouldReturnNull_WhenHttpContextIsNull()
    {
        // Arrange
        var accessor = new HttpContextAccessor
        {
            HttpContext = null
        };

        var tenantContext = new TenantContext(accessor);

        // Act
        var actualTenantId = tenantContext.TenantId;

        // Assert
        Assert.Null(actualTenantId);
    }
}
