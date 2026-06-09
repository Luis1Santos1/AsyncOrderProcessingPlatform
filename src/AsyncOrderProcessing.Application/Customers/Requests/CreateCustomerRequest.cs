namespace AsyncOrderProcessing.Application.Customers.Requests;

public sealed record CreateCustomerRequest(
    string Name,
    string Email,
    string Document);