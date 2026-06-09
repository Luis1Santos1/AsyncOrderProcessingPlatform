using AsyncOrderProcessing.Domain.Enums;

namespace AsyncOrderProcessing.Domain.Entities;

public sealed class Payment
{
    private Payment()
    {
    }

    private Payment(Guid orderId, decimal amount, string provider)
    {
        Id = Guid.NewGuid();
        OrderId = orderId;
        Amount = amount;
        Provider = provider;
        Status = PaymentStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public Order? Order { get; private set; }

    public decimal Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public string Provider { get; private set; } = string.Empty;
    public string? FailureReason { get; private set; }

    public DateTime CreatedAt { get; private set; }
    public DateTime? ProcessedAt { get; private set; }

    public static Payment CreatePending(Guid orderId, decimal amount, string provider)
    {
        if (orderId == Guid.Empty)
            throw new ArgumentException("Order id is required.", nameof(orderId));

        if (amount <= 0)
            throw new ArgumentException("Payment amount must be greater than zero.", nameof(amount));

        return new Payment(orderId, amount, provider);
    }
}