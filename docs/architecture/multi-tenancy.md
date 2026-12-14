# Klarwerk — Multi-Tenancy Architecture

## 1. Purpose

Klarwerk is designed as a multi-tenant business platform.

Multiple independent companies can use the same application while keeping their business data isolated.

Each company represents a **Tenant**.

For example:

- Company A uses Klarwerk.
- Company B uses Klarwerk.
- Company C uses Klarwerk.

All companies share the application infrastructure, but each company can access only its own authorised data.

## 2. Multi-Tenancy Strategy

The initial architecture uses a shared application and shared PostgreSQL database.

Tenant-owned records contain a `TenantId` column.

This approach is commonly called shared-database, shared-schema multi-tenancy.

Example:

| Customer ID | Tenant ID | Customer |
|---|---|---|
| C001 | T001 | Customer A |
| C002 | T001 | Customer B |
| C003 | T002 | Customer C |
| C004 | T002 | Customer D |

Company T001 must never access records belonging to T002.

## 3. Core Domain Entities

### Tenant

Represents a business customer using Klarwerk.

Initial properties:

- `Id`
- `Name`
- `Slug`
- `CreatedAtUtc`

The tenant slug must be unique.

### Customer

Represents a customer record belonging to a tenant.

Initial properties:

- `Id`
- `TenantId`
- `Name`
- `Email`
- `CreatedAtUtc`

Every customer must belong to a valid tenant.

## 4. Tenant Identification

Tenant identity must be determined using authenticated user information.

The intended request flow is:

1. A user authenticates.
2. The authentication system validates the user's identity.
3. The application determines which tenant the user is authorised to access.
4. The tenant context exposes the authorised tenant ID.
5. Application services use that context when accessing tenant-owned data.

The application must not trust an arbitrary `TenantId` supplied by the frontend, query string or HTTP header.

A tenant ID claim alone is not sufficient unless the application also verifies that the user is authorised to access that tenant.

## 5. Tenant Context Abstraction

The Application layer defines an abstraction for accessing the current tenant.

Current interface:

```csharp
namespace BusinessFlow.Application.Abstractions;

public interface ITenantContext
{
    Guid? TenantId { get; }
}
```

The nullable tenant ID allows the application to represent requests where no tenant has been established.

Tenant-owned operations must fail closed when no valid tenant context is available.

## 6. Tenant-Aware Database Access

Entity Framework Core will provide tenant-aware data access.

The planned implementation includes:

- A scoped tenant context.
- EF Core global query filters.
- Explicit tenant validation in application operations.
- Tenant-aware create, update and delete operations.

Example query:

```csharp
var customers = await dbContext.Customers
    .Where(x => x.TenantId == tenantId)
    .ToListAsync();
```

Global query filters will provide an additional protection layer.

They do not replace authorisation checks or explicit tenant validation.

## 7. Data Isolation Rules

The following rules are mandatory:

1. Every tenant-owned entity must have a tenant association.
2. A user can only access tenants they are authorised to use.
3. Queries must be scoped to the current tenant.
4. New records must receive the authorised tenant ID from trusted application context.
5. Clients must not be allowed to assign arbitrary tenant IDs.
6. Updates and deletes must verify tenant ownership.
7. Missing tenant context must never expose all tenant records.
8. Background jobs must carry and validate their tenant context.
9. External integrations must not bypass tenant isolation.
10. Cross-tenant access must be covered by automated tests.

## 8. Database Constraints

The database should enforce important ownership relationships.

Current implementation:

- `tenants` table.
- `customers` table.
- `customers.TenantId` foreign key referencing `tenants.Id`.
- Unique index on `tenants.Slug`.
- Composite index on `customers.TenantId` and `customers.Email`.
- Restricted deletion of tenants that still own customers.

Additional constraints and indexes will be introduced as business requirements evolve.

## 9. Security and Authorisation

Tenant isolation is a security boundary.

The application must consider:

- Authentication.
- Tenant membership.
- Role-based authorisation.
- Resource ownership.
- API-level access control.
- Background processing permissions.
- Audit trails.

A valid authenticated user must not automatically be assumed to have access to every tenant.

## 10. Testing Strategy

Tenant isolation requires dedicated automated tests.

Important scenarios:

| Scenario | Expected result |
|---|---|
| Tenant A retrieves its customers | Allowed |
| Tenant B retrieves its customers | Allowed |
| Tenant A retrieves Tenant B customers | Denied |
| Tenant A updates Tenant B customer | Denied |
| Tenant A deletes Tenant B customer | Denied |
| Request has no tenant context | Denied for tenant-owned operations |
| Client submits another tenant ID | Ignored or rejected |
| User is not a member of requested tenant | Denied |

Tests should use separate tenants and separate users to verify real isolation behaviour.

## 11. Future Considerations

Potential future improvements:

- Tenant-specific configuration.
- Tenant-level feature subscriptions.
- Tenant-specific AI provider settings.
- Tenant usage limits and quotas.
- Tenant-level audit logging.
- Tenant-specific document storage.
- Separate database deployment for customers with special isolation requirements.

These capabilities will be introduced when justified by customer requirements.

---

**Document status:** Initial architecture documentation.

**Product:** Klarwerk

**Internal solution:** BusinessFlow