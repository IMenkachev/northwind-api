namespace Northwind.Api.Features.Customers.GetCustomers;

public sealed record CustomerOverviewResponse(
    string Id,
    string CompanyName,
    string? ContactName,
    string? Country,
    int OrderCount);
