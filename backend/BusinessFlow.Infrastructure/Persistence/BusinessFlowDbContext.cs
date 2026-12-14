using BusinessFlow.Application.Abstractions;
using BusinessFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BusinessFlow.Infrastructure.Persistence;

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

            entity.HasIndex(x => x.Slug).IsUnique();

            entity.Property(x => x.CreatedAtUtc)
                .IsRequired();
        });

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

            entity.HasOne(x => x.Tenant)
                .WithMany()
                .HasForeignKey(x => x.TenantId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new { x.TenantId, x.Email });

            entity.HasQueryFilter(customer =>
                CurrentTenantId.HasValue &&
                customer.TenantId == CurrentTenantId.Value);
        });
    }

    public override int SaveChanges()
    {
        ValidateCustomerWrites();
        return base.SaveChanges();
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ValidateCustomerWrites();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        ValidateCustomerWrites();
        return base.SaveChangesAsync(cancellationToken);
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

    private void ValidateCustomerWrites()
    {
        var customerEntries = ChangeTracker
            .Entries<Customer>()
            .Where(entry =>
                entry.State is EntityState.Added
                    or EntityState.Modified
                    or EntityState.Deleted);

        foreach (var entry in customerEntries)
        {
            if (!CurrentTenantId.HasValue)
            {
                throw new InvalidOperationException(
                    "A valid tenant context is required to modify customers.");
            }

            var tenantIdProperty =
                entry.Property(customer => customer.TenantId);

            if (tenantIdProperty.CurrentValue != CurrentTenantId.Value)
            {
                throw new InvalidOperationException(
                    "You cannot modify a customer belonging to another tenant.");
            }

            if (entry.State is EntityState.Modified or EntityState.Deleted)
            {
                if (tenantIdProperty.OriginalValue != CurrentTenantId.Value)
                {
                    throw new InvalidOperationException(
                        "You cannot modify a customer belonging to another tenant.");
                }
            }
        }
    }
}