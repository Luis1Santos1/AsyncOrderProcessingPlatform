using AsyncOrderProcessing.Application.Reports.Responses;

namespace AsyncOrderProcessing.Application.Abstractions.Reports;

public interface IOrderReportsService
{
    Task<OrderSummaryResponse> GetOrderSummaryAsync(CancellationToken cancellationToken);
    Task<IReadOnlyCollection<OrdersByStatusResponse>> GetOrdersByStatusAsync(CancellationToken cancellationToken);
}