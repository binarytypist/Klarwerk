namespace BusinessFlow.Application.Abstractions;

/// <summary>
/// Raised when a tenant context is missing or a cross-tenant access is
/// attempted. Mapped to HTTP 403 at the API boundary.
/// </summary>
public sealed class TenantAuthorizationException(string message)
    : Exception(message);
