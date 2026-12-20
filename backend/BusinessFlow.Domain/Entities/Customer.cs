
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
        {
            throw new ArgumentException(
                "Tenant ID is required.",
                nameof(tenantId));
        }

        Id = Guid.NewGuid();
        TenantId = tenantId;
        CreatedAtUtc = DateTime.UtcNow;

        Update(name, email);
    }

    public void Update(
        string name,
        string email)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Customer name is required.",
                nameof(name));
        }

        var normalizedName = name.Trim();

        if (normalizedName.Length > 200)
        {
            throw new ArgumentException(
                "Customer name cannot exceed 200 characters.",
                nameof(name));
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException(
                "Customer email is required.",
                nameof(email));
        }

        var normalizedEmail = email.Trim().ToLowerInvariant();

        if (normalizedEmail.Length > 320)
        {
            throw new ArgumentException(
                "Customer email cannot exceed 320 characters.",
                nameof(email));
        }

        Name = normalizedName;
        Email = normalizedEmail;
    }
}
