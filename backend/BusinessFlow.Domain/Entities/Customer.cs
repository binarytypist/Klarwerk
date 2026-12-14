namespace BusinessFlow.Domain.Entities;

public class Customer
{
    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public DateTime CreatedAtUtc { get; private set; }

    public Tenant Tenant { get; private set; } = null!;

    private Customer()
    {
    }

    public Customer(
        Guid tenantId,
        string name,
        string email)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.", nameof(tenantId));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Customer name is required.", nameof(name));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Customer email is required.", nameof(email));

        Id = Guid.NewGuid();
        TenantId = tenantId;
        Name = name.Trim();
        Email = email.Trim();
        CreatedAtUtc = DateTime.UtcNow;
    }
}