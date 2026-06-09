namespace AsyncOrderProcessing.Application.Orders.Responses;

public sealed record OrderResponse(
    Guid Id,
    Guid CustomerId,
    decimal TotalAmount,
    string Status,
    DateTime CreatedAt,
    IReadOnlyCollection<OrderItemResponse> Items,
    PaymentResponse? Payment);

public sealed record OrderItemResponse(
    Guid Id,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal TotalPrice);

public sealed record PaymentResponse(
    Guid Id,
    decimal Amount,
    string Status,
    string Provider,
    string? FailureReason,
    DateTime CreatedAt,
    DateTime? ProcessedAt);