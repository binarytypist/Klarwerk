
using BusinessFlow.Application.Abstractions;
using BusinessFlow.Application.Exceptions;
using BusinessFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BusinessFlow.Infrastructure.Persistence;

/// <summary>
/// EF Core database context for BusinessFlow.
/// Applies tenant-aware query filters and validates customer writes.
/// </summary>
public class BusinessFlowDbContext(
    DbContextOptions<BusinessFlowDbContext> options,
    ITenantContext tenantContext)
    : DbContext(options)
{
    private Guid? CurrentTenantId => tenantContext.TenantId;

    public DbSet<Tenant> Tenants => Set<Tenant>();

    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureTenant(modelBuilder);
        ConfigureCustomer(modelBuilder);
    }

    private static void ConfigureTenant(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.ToTable("tenants");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(x => x.Slug)
                .HasMaxLength(100)
                .IsRequired();

            // Tenant slugs must be globally unique.
            entity.HasIndex(x => x.Slug)
                .IsUnique();

            entity.Property(x => x.CreatedAtUtc)
                .IsRequired();
        });
    }

    private void ConfigureCustomer(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("customers");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(x => x.Email)
                .HasMaxLength(320)
                .IsRequired();

            entity.Property(x => x.CreatedAtUtc)
                .IsRequired();

            // Every customer must belong to an existing tenant.
            // A tenant cannot be deleted while it has customers.
            entity.HasOne(x => x.Tenant)
                .WithMany()
                .HasForeignKey(x => x.TenantId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            // Email addresses are unique within each tenant,
            // not across the entire application.
            entity.HasIndex(x => new { x.TenantId, x.Email })
                .IsUnique();

            // Automatically restrict customer queries to the current tenant.
            // A missing tenant context returns no customers.
            entity.HasQueryFilter(customer =>
                customer.TenantId == CurrentTenantId);
        });
    }

    // Synchronous save operations.
    public override int SaveChanges()
    {
        return SaveChanges(acceptAllChangesOnSuccess: true);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ValidateCustomerWrites();

        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    // Asynchronous save operations.
    public override Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return SaveChangesAsync(
            acceptAllChangesOnSuccess: true,
            cancellationToken);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        ValidateCustomerWrites();

        return base.SaveChangesAsync(
            acceptAllChangesOnSuccess,
            cancellationToken);
    }

    /// <summary>
    /// Ensures customer writes belong to the current tenant.
    /// Validation happens before EF Core persists any changes.
    /// </summary>
    private void ValidateCustomerWrites()
    {
        var currentTenantId = CurrentTenantId;

        // No tenant context means customer writes are forbidden.
        if (!currentTenantId.HasValue)
        {
            if (ChangeTracker.Entries<Customer>().Any(entry =>
                    entry.State is EntityState.Added
                        or EntityState.Modified
                        or EntityState.Deleted))
            {
                throw new TenantViolationException(
                    "A valid tenant context is required to modify customers.");
            }

            return;
        }

        var customerEntries = ChangeTracker
            .Entries<Customer>()
            .Where(entry =>
                entry.State is EntityState.Added
                    or EntityState.Modified
                    or EntityState.Deleted);

        foreach (var entry in customerEntries)
        {
            var tenantIdProperty =
                entry.Property(customer => customer.TenantId);

            // The current tenant must own the customer.
            if (tenantIdProperty.CurrentValue != currentTenantId.Value)
            {
                throw new TenantViolationException(
                    "You cannot modify a customer belonging to another tenant.");
            }

            // Existing customers must have belonged to this tenant
            // before the update or delete operation.
            if (entry.State is EntityState.Modified or EntityState.Deleted)
            {
                if (tenantIdProperty.OriginalValue != currentTenantId.Value)
                {
                    throw new TenantViolationException(
                        "You cannot modify a customer belonging to another tenant.");
                }
            }
        }
    }
}
