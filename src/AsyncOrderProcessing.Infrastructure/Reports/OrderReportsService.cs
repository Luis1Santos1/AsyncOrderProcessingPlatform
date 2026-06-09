using AsyncOrderProcessing.Application.Abstractions.Reports;
using AsyncOrderProcessing.Application.Reports.Responses;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace AsyncOrderProcessing.Infrastructure.Reports;

public sealed class OrderReportsService : IOrderReportsService
{
    private readonly string _connectionString;

    public OrderReportsService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");
    }

    public async Task<OrderSummaryResponse> GetOrderSummaryAsync(CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT
                COUNT(*) AS "TotalOrders",
                COUNT(*) FILTER (WHERE status = 'Pending') AS "PendingOrders",
                COUNT(*) FILTER (WHERE status = 'PaymentProcessing') AS "PaymentProcessingOrders",
                COUNT(*) FILTER (WHERE status = 'Paid') AS "PaidOrders",
                COUNT(*) FILTER (WHERE status = 'PaymentFailed') AS "PaymentFailedOrders",
                COUNT(*) FILTER (WHERE status = 'Cancelled') AS "CancelledOrders",
                COUNT(*) FILTER (WHERE status = 'Completed') AS "CompletedOrders",
                COALESCE(SUM(total_amount), 0) AS "TotalRevenue"
            FROM orders;
            """;

        await using var connection = new NpgsqlConnection(_connectionString);

        var result = await connection.QuerySingleAsync<OrderSummaryResponse>(
            new CommandDefinition(sql, cancellationToken: cancellationToken));

        return result;
    }

    public async Task<IReadOnlyCollection<OrdersByStatusResponse>> GetOrdersByStatusAsync(CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT
                status AS "Status",
                COUNT(*) AS "Total"
            FROM orders
            GROUP BY status
            ORDER BY COUNT(*) DESC;
            """;

        await using var connection = new NpgsqlConnection(_connectionString);

        var result = await connection.QueryAsync<OrdersByStatusResponse>(
            new CommandDefinition(sql, cancellationToken: cancellationToken));

        return result.ToList();
    }
}