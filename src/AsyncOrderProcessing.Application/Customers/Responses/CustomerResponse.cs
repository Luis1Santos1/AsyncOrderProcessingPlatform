namespace AsyncOrderProcessing.Application.Customers.Responses;

public sealed record CustomerResponse(
    Guid Id,
    string Name,
    string Email,
    string Document,
    DateTime CreatedAt,
    DateTime? UpdatedAt);