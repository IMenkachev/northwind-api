namespace Northwind.Api.Features.Customers.GetCustomerDetail;

public sealed record CustomerDetailResponse(
    string Id,
    string CompanyName,
    string? ContactName,
    string? ContactTitle,
    string? Address,
    string? City,
    string? Region,
    string? PostalCode,
    string? Country,
    string? Phone,
    IReadOnlyList<OrderSummaryResponse> Orders);

public sealed record OrderSummaryResponse(
    int Id,
    DateOnly? OrderedAt,
    decimal TotalValue,
    int ProductCount);
