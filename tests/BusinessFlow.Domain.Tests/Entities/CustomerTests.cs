using BusinessFlow.Domain.Entities;

namespace BusinessFlow.Domain.Tests.Entities;

public class CustomerTests
{
    [Fact]
    public void Constructor_ShouldCreateCustomer_WhenInputIsValid()
    {
        var tenantId = Guid.NewGuid();

        var customer = new Customer(
            tenantId,
            "Acme GmbH",
            "contact@acme.de");

        Assert.NotEqual(Guid.Empty, customer.Id);
        Assert.Equal(tenantId, customer.TenantId);
        Assert.Equal("Acme GmbH", customer.Name);
        Assert.Equal("contact@acme.de", customer.Email);
        Assert.Equal(DateTimeKind.Utc, customer.CreatedAtUtc.Kind);
    }

    [Fact]
    public void Constructor_ShouldRejectEmptyTenantId()
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new Customer(
                Guid.Empty,
                "Acme GmbH",
                "contact@acme.de"));

        Assert.Equal("tenantId", exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_ShouldRejectInvalidName(string? name)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new Customer(
                Guid.NewGuid(),
                name!,
                "contact@acme.de"));

        Assert.Equal("name", exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_ShouldRejectInvalidEmail(string? email)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new Customer(
                Guid.NewGuid(),
                "Acme GmbH",
                email!));

        Assert.Equal("email", exception.ParamName);
    }

    [Fact]
    public void Constructor_ShouldNormalizeNameAndEmail()
    {
        var customer = new Customer(
            Guid.NewGuid(),
            "  Acme GmbH  ",
            "  CONTACT@ACME.DE  ");

        Assert.Equal("Acme GmbH", customer.Name);
        Assert.Equal("contact@acme.de", customer.Email);
    }

    [Fact]
    public void Update_ShouldTrimNameAndNormalizeEmail()
    {
        var customer = CreateCustomer();

        customer.Update(
            "  Updated Name  ",
            "  CONTACT@ACME.DE  ");

        Assert.Equal("Updated Name", customer.Name);
        Assert.Equal("contact@acme.de", customer.Email);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Update_ShouldRejectInvalidName(string? name)
    {
        var customer = CreateCustomer();

        var exception = Assert.Throws<ArgumentException>(
            () => customer.Update(name!, "new@acme.de"));

        Assert.Equal("name", exception.ParamName);
        Assert.Equal("Acme GmbH", customer.Name);
        Assert.Equal("contact@acme.de", customer.Email);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Update_ShouldRejectInvalidEmail(string? email)
    {
        var customer = CreateCustomer();

        var exception = Assert.Throws<ArgumentException>(
            () => customer.Update("Updated Name", email!));

        Assert.Equal("email", exception.ParamName);
        Assert.Equal("Acme GmbH", customer.Name);
        Assert.Equal("contact@acme.de", customer.Email);
    }

    [Fact]
    public void Update_ShouldRejectNameExceedingMaximumLength()
    {
        var customer = CreateCustomer();

        var exception = Assert.Throws<ArgumentException>(
            () => customer.Update(
                new string('A', 201),
                "new@acme.de"));

        Assert.Equal("name", exception.ParamName);
        Assert.Equal("Acme GmbH", customer.Name);
        Assert.Equal("contact@acme.de", customer.Email);
    }

    [Fact]
    public void Update_ShouldRejectEmailExceedingMaximumLength()
    {
        var customer = CreateCustomer();
        var email = new string('a', 313) + "@acme.de";

        var exception = Assert.Throws<ArgumentException>(
            () => customer.Update("Updated Name", email));

        Assert.Equal("email", exception.ParamName);
        Assert.Equal("Acme GmbH", customer.Name);
        Assert.Equal("contact@acme.de", customer.Email);
    }

    [Fact]
    public void Update_ShouldAcceptNameAtMaximumLength()
    {
        var customer = CreateCustomer();
        var name = new string('A', 200);

        customer.Update(name, "new@acme.de");

        Assert.Equal(name, customer.Name);
    }

    [Fact]
    public void Update_ShouldAcceptEmailAtMaximumLength()
    {
        var customer = CreateCustomer();
        var email = new string('a', 312) + "@acme.de";

        customer.Update("Updated Name", email);

        Assert.Equal(email, customer.Email);
        Assert.Equal(320, customer.Email.Length);
    }

    private static Customer CreateCustomer()
    {
        return new Customer(
            Guid.NewGuid(),
            "Acme GmbH",
            "contact@acme.de");
    }
}
