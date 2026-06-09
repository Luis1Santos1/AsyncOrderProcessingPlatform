using AsyncOrderProcessing.Application.Customers.Requests;
using AsyncOrderProcessing.Application.Customers.Responses;
using AsyncOrderProcessing.Domain.Entities;
using AsyncOrderProcessing.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AsyncOrderProcessing.Api.Endpoints;

public static class CustomerEndpoints
{
    public static IEndpointRouteBuilder MapCustomerEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/customers")
            .WithTags("Customers");

        group.MapPost("/", async (
            CreateCustomerRequest request,
            AsyncOrdersDbContext dbContext,
            CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(request.Name) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Document))
            {
                return Results.BadRequest("Name, email and document are required.");
            }

            var emailAlreadyExists = await dbContext.Customers
                .AnyAsync(customer => customer.Email == request.Email.Trim().ToLowerInvariant(), cancellationToken);

            if (emailAlreadyExists)
                return Results.Conflict("A customer with this email already exists.");

            var customer = Customer.Create(request.Name, request.Email, request.Document);

            dbContext.Customers.Add(customer);
            await dbContext.SaveChangesAsync(cancellationToken);

            var response = new CustomerResponse(
                customer.Id,
                customer.Name,
                customer.Email,
                customer.Document,
                customer.CreatedAt,
                customer.UpdatedAt);

            return Results.Created($"/api/customers/{customer.Id}", response);
        })
        .WithName("CreateCustomer")
        .WithSummary("Creates a new customer.");

        group.MapGet("/", async (
            AsyncOrdersDbContext dbContext,
            CancellationToken cancellationToken) =>
        {
            var customers = await dbContext.Customers
                .AsNoTracking()
                .OrderByDescending(customer => customer.CreatedAt)
                .Select(customer => new CustomerResponse(
                    customer.Id,
                    customer.Name,
                    customer.Email,
                    customer.Document,
                    customer.CreatedAt,
                    customer.UpdatedAt))
                .ToListAsync(cancellationToken);

            return Results.Ok(customers);
        })
        .WithName("GetCustomers")
        .WithSummary("Gets all customers.");

        group.MapGet("/{id:guid}", async (
            Guid id,
            AsyncOrdersDbContext dbContext,
            CancellationToken cancellationToken) =>
        {
            var customer = await dbContext.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(customer => customer.Id == id, cancellationToken);

            if (customer is null)
                return Results.NotFound();

            var response = new CustomerResponse(
                customer.Id,
                customer.Name,
                customer.Email,
                customer.Document,
                customer.CreatedAt,
                customer.UpdatedAt);

            return Results.Ok(response);
        })
        .WithName("GetCustomerById")
        .WithSummary("Gets a customer by id.");

        return app;
    }
}