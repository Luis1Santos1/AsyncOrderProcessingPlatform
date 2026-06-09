using AsyncOrderProcessing.Application.Orders.Requests;
using AsyncOrderProcessing.Application.Orders.Responses;
using AsyncOrderProcessing.Domain.Entities;
using AsyncOrderProcessing.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AsyncOrderProcessing.Api.Endpoints;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/orders")
            .WithTags("Orders");

        group.MapPost("/", async (
            CreateOrderRequest request,
            AsyncOrdersDbContext dbContext,
            CancellationToken cancellationToken) =>
        {
            if (request.CustomerId == Guid.Empty)
                return Results.BadRequest("CustomerId is required.");

            if (request.Items is null || request.Items.Count == 0)
                return Results.BadRequest("Order must have at least one item.");

            var customerExists = await dbContext.Customers
                .AnyAsync(customer => customer.Id == request.CustomerId, cancellationToken);

            if (!customerExists)
                return Results.NotFound("Customer not found.");

            try
            {
                var orderItems = request.Items
                    .Select(item => (item.ProductName, item.Quantity, item.UnitPrice));

                var order = Order.Create(request.CustomerId, orderItems);

                dbContext.Orders.Add(order);
                await dbContext.SaveChangesAsync(cancellationToken);

                return Results.Created($"/api/orders/{order.Id}", MapToResponse(order));
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(ex.Message);
            }
        })
        .WithName("CreateOrder")
        .WithSummary("Creates a new order.");

        group.MapGet("/", async (
            AsyncOrdersDbContext dbContext,
            CancellationToken cancellationToken) =>
        {
            var orders = await dbContext.Orders
                .AsNoTracking()
                .Include(order => order.Items)
                .Include(order => order.Payment)
                .OrderByDescending(order => order.CreatedAt)
                .ToListAsync(cancellationToken);

            return Results.Ok(orders.Select(MapToResponse));
        })
        .WithName("GetOrders")
        .WithSummary("Gets all orders.");

        group.MapGet("/{id:guid}", async (
            Guid id,
            AsyncOrdersDbContext dbContext,
            CancellationToken cancellationToken) =>
        {
            var order = await dbContext.Orders
                .AsNoTracking()
                .Include(order => order.Items)
                .Include(order => order.Payment)
                .FirstOrDefaultAsync(order => order.Id == id, cancellationToken);

            if (order is null)
                return Results.NotFound();

            return Results.Ok(MapToResponse(order));
        })
        .WithName("GetOrderById")
        .WithSummary("Gets an order by id.");

        group.MapPost("/{id:guid}/cancel", async (
            Guid id,
            AsyncOrdersDbContext dbContext,
            CancellationToken cancellationToken) =>
        {
            var order = await dbContext.Orders
                .Include(order => order.Items)
                .Include(order => order.Payment)
                .FirstOrDefaultAsync(order => order.Id == id, cancellationToken);

            if (order is null)
                return Results.NotFound();

            try
            {
                order.Cancel();
                await dbContext.SaveChangesAsync(cancellationToken);

                return Results.Ok(MapToResponse(order));
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(ex.Message);
            }
        })
        .WithName("CancelOrder")
        .WithSummary("Cancels an order.");

        return app;
    }

    private static OrderResponse MapToResponse(Order order)
    {
        return new OrderResponse(
            order.Id,
            order.CustomerId,
            order.TotalAmount,
            order.Status.ToString(),
            order.CreatedAt,
            order.Items.Select(item => new OrderItemResponse(
                item.Id,
                item.ProductName,
                item.Quantity,
                item.UnitPrice,
                item.TotalPrice)).ToList(),
            order.Payment is null
                ? null
                : new PaymentResponse(
                    order.Payment.Id,
                    order.Payment.Amount,
                    order.Payment.Status.ToString(),
                    order.Payment.Provider,
                    order.Payment.FailureReason,
                    order.Payment.CreatedAt,
                    order.Payment.ProcessedAt));
    }
}