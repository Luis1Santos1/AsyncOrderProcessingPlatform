namespace AsyncOrderProcessing.Domain.Entities;

public sealed class Customer
{
    private Customer()
    {
    }

    private Customer(string name, string email, string document)
    {
        Id = Guid.NewGuid();
        Name = name;
        Email = email;
        Document = document;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Document { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public ICollection<Order> Orders { get; private set; } = new List<Order>();

    public static Customer Create(string name, string email, string document)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Customer name is required.", nameof(name));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Customer email is required.", nameof(email));

        if (string.IsNullOrWhiteSpace(document))
            throw new ArgumentException("Customer document is required.", nameof(document));

        return new Customer(name.Trim(), email.Trim().ToLowerInvariant(), document.Trim());
    }
}