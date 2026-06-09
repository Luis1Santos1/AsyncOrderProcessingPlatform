using AsyncOrderProcessing.Domain.Enums;

namespace AsyncOrderProcessing.Domain.Entities;

public sealed class Order
{
    private Order()
    {
    }

    private Order(Guid customerId)
    {
        Id = Guid.NewGuid();
        CustomerId = customerId;
        Status = OrderStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public Customer? Customer { get; private set; }

    public decimal TotalAmount { get; private set; }
    public OrderStatus Status { get; private set; }

    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public ICollection<OrderItem> Items { get; private set; } = new List<OrderItem>();
    public Payment? Payment { get; private set; }

    public static Order Create(
        Guid customerId,
        IEnumerable<(string ProductName, int Quantity, decimal UnitPrice)> items)
    {
        if (customerId == Guid.Empty)
            throw new ArgumentException("Customer id is required.", nameof(customerId));

        var order = new Order(customerId);

        foreach (var item in items)
        {
            order.AddItem(item.ProductName, item.Quantity, item.UnitPrice);
        }

        if (!order.Items.Any())
            throw new InvalidOperationException("Order must have at least one item.");

        order.TotalAmount = order.Items.Sum(item => item.TotalPrice);
        order.Payment = Payment.CreatePending(order.Id, order.TotalAmount, "SimulatedProvider");

        return order;
    }

    public void AddItem(string productName, int quantity, decimal unitPrice)
    {
        Items.Add(OrderItem.Create(Id, productName, quantity, unitPrice));
    }

    public void Cancel()
    {
        if (Status is OrderStatus.Completed or OrderStatus.Paid)
            throw new InvalidOperationException("Paid or completed orders cannot be cancelled.");

        Status = OrderStatus.Cancelled;
        UpdatedAt = DateTime.UtcNow;
    }
}