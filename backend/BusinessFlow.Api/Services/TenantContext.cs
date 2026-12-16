using System.Security.Claims;
using BusinessFlow.Application.Abstractions;
using Microsoft.AspNetCore.Http;

namespace BusinessFlow.Api.Services;

public sealed class TenantContext(
    IHttpContextAccessor httpContextAccessor)
    : ITenantContext
{
    public Guid? TenantId
    {
        get
        {
            var tenantIdClaim = httpContextAccessor
                .HttpContext?
                .User
                .FindFirstValue(TenantClaimTypes.TenantId);

            if (Guid.TryParse(tenantIdClaim, out var tenantId)
                && tenantId != Guid.Empty)
            {
                return tenantId;
            }

            return null;
        }
    }
}