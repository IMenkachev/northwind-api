namespace Northwind.Api.Data.Entities;

public sealed class Customer
{
    public required string Id { get; init; }
    public required string CompanyName { get; init; }
    public string? ContactName { get; init; }
    public string? ContactTitle { get; init; }
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? Region { get; init; }
    public string? PostalCode { get; init; }
    public string? Country { get; init; }
    public string? Phone { get; init; }

    public ICollection<Order> Orders { get; init; } = [];
}
