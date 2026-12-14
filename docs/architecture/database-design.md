\# Klarwerk — Database Design



\## 1. Overview



Klarwerk uses PostgreSQL as its primary relational database.



Entity Framework Core (EF Core) is used for:



\- Object-relational mapping.

\- Database access.

\- Entity configuration.

\- Schema migrations.

\- Relationship management.



The database initially follows a shared-database, shared-schema multi-tenant architecture.



\## 2. Database Environment



Current development configuration:



| Setting | Value |

|---|---|

| Database | PostgreSQL |

| PostgreSQL version | 17 |

| Database name | businessflow |

| Database user | businessflow\_user |

| Docker container | businessflow-postgres |

| Host port | 5433 |

| Container port | 5432 |



Connection credentials are stored in local development configuration and must not be committed to Git.



\## 3. Current Database Tables



The current database contains:



| Table | Purpose |

|---|---|

| `tenants` | Stores business tenant information |

| `customers` | Stores customer records belonging to tenants |

| `\_\_EFMigrationsHistory` | Tracks applied EF Core migrations |



\## 4. Entity: Tenant



Table: `tenants`



| Column | PostgreSQL type | Constraints |

|---|---|---|

| Id | uuid | Primary key, not null |

| Name | varchar(200) | Not null |

| Slug | varchar(100) | Not null, unique |

| CreatedAtUtc | timestamptz | Not null |



\### Responsibilities



\- Represents a business using Klarwerk.

\- Provides a unique tenant identifier.

\- Stores the business name and URL-friendly slug.

\- Acts as the ownership boundary for tenant-specific records.



\## 5. Entity: Customer



Table: `customers`



| Column | PostgreSQL type | Constraints |

|---|---|---|

| Id | uuid | Primary key, not null |

| TenantId | uuid | Foreign key, not null |

| Name | varchar(200) | Not null |

| Email | varchar(320) | Not null |

| CreatedAtUtc | timestamptz | Not null |



\### Responsibilities



\- Stores customer information.

\- Associates each customer with a tenant.

\- Prevents customers from existing without a valid tenant.



\## 6. Entity Relationships



A tenant can own multiple customers.



A customer belongs to exactly one tenant.



Relationship:



```text

Tenant (1) ---------------- (\*) Customer

&#x20; Id                              TenantId

&#x20; Name                            Id

&#x20; Slug                            Name

&#x20; CreatedAtUtc                    Email

&#x20;                                 CreatedAtUtc

```



The relationship is enforced through a PostgreSQL foreign key:



`customers.TenantId` references `tenants.Id`.



The foreign key uses restricted deletion to prevent deleting a tenant while customer records still reference it.



\## 7. Indexes



Current indexes:



| Table | Index | Purpose |

|---|---|---|

| tenants | PK\_tenants | Unique tenant identification |

| tenants | IX\_tenants\_Slug | Unique tenant slug |

| customers | PK\_customers | Unique customer identification |

| customers | IX\_customers\_TenantId\_Email | Tenant-scoped customer lookup |



The composite customer index supports queries that filter by tenant and email.



\## 8. Database Migrations



EF Core migrations maintain the database schema.



Current migrations:



| Migration | Purpose |

|---|---|

| InitialCreate | Creates the initial database schema |

| AddTenantAndCustomerOwnership | Introduces tenants and customer ownership |



Migration files are maintained in:



`backend/BusinessFlow.Infrastructure/Persistence/Migrations/`



\### Useful Commands



List migrations:



```powershell

dotnet ef migrations list `

&#x20;   --project backend\\BusinessFlow.Infrastructure `

&#x20;   --startup-project backend\\BusinessFlow.Api `

&#x20;   --context BusinessFlowDbContext

```



Apply migrations:



```powershell

dotnet ef database update `

&#x20;   --project backend\\BusinessFlow.Infrastructure `

&#x20;   --startup-project backend\\BusinessFlow.Api `

&#x20;   --context BusinessFlowDbContext

```



Create a migration:



```powershell

dotnet ef migrations add MigrationName `

&#x20;   --project backend\\BusinessFlow.Infrastructure `

&#x20;   --startup-project backend\\BusinessFlow.Api `

&#x20;   --context BusinessFlowDbContext

```



\## 9. Database Design Principles



1\. Use UUID identifiers for entities.

2\. Enforce required fields through database constraints.

3\. Define explicit relationships between entities.

4\. Use indexes for frequently queried data.

5\. Associate tenant-owned records with a tenant.

6\. Avoid relying exclusively on application code for referential integrity.

7\. Use migrations to track schema changes.

8\. Keep database credentials out of source control.

9\. Use UTC timestamps for stored dates and times.

10\. Review indexes as query patterns evolve.



\## 10. Planned Database Entities



Future entities will be introduced according to product requirements.



Potential additions:



\- Users

\- TenantMemberships

\- Roles and Permissions

\- Projects

\- Tasks

\- Workflows

\- WorkflowExecutions

\- Documents

\- AIProcessingJobs

\- AuditLogs

\- IntegrationConnections



These are planned entities, not existing database tables.



\---



\*\*Document status:\*\* Initial database documentation.



\*\*Product:\*\* Klarwerk



\*\*Internal solution:\*\* BusinessFlow

