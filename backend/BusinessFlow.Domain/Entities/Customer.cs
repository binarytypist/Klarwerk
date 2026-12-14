namespace BusinessFlow.Domain.Entities;

public class Customer
{
    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public DateTime CreatedAtUtc { get; private set; }

    private Customer()
    {
    }

    public Customer(string name, string email)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Customer name is required.");

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Customer email is required.");

        Id = Guid.NewGuid();
        Name = name.Trim();
        Email = email.Trim();
        CreatedAtUtc = DateTime.UtcNow;
    }
}