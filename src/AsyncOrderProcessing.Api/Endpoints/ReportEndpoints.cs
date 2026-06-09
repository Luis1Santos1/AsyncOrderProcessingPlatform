using AsyncOrderProcessing.Application.Abstractions.Reports;

namespace AsyncOrderProcessing.Api.Endpoints;

public static class ReportEndpoints
{
    public static IEndpointRouteBuilder MapReportEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports")
            .WithTags("Reports");

        group.MapGet("/orders-summary", async (
            IOrderReportsService reportsService,
            CancellationToken cancellationToken) =>
        {
            var report = await reportsService.GetOrderSummaryAsync(cancellationToken);
            return Results.Ok(report);
        })
        .WithName("GetOrdersSummary")
        .WithSummary("Gets an order summary report using Dapper.");

        group.MapGet("/orders-by-status", async (
            IOrderReportsService reportsService,
            CancellationToken cancellationToken) =>
        {
            var report = await reportsService.GetOrdersByStatusAsync(cancellationToken);
            return Results.Ok(report);
        })
        .WithName("GetOrdersByStatus")
        .WithSummary("Gets orders grouped by status using Dapper.");

        return app;
    }
}