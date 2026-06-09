namespace AsyncOrderProcessing.Application.Reports.Responses;

public sealed class OrdersByStatusResponse
{
    public string Status { get; init; } = string.Empty;
    public long Total { get; init; }
}