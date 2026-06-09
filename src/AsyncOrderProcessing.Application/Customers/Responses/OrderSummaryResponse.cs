namespace AsyncOrderProcessing.Application.Reports.Responses;

public sealed class OrderSummaryResponse
{
    public long TotalOrders { get; init; }
    public long PendingOrders { get; init; }
    public long PaymentProcessingOrders { get; init; }
    public long PaidOrders { get; init; }
    public long PaymentFailedOrders { get; init; }
    public long CancelledOrders { get; init; }
    public long CompletedOrders { get; init; }
    public decimal TotalRevenue { get; init; }
}