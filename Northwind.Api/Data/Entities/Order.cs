namespace Northwind.Api.Data.Entities;

public sealed class Order
{
    public int Id { get; init; }
    public required string CustomerId { get; init; }
    public DateOnly? OrderDate { get; init; }
    public DateOnly? RequiredDate { get; init; }
    public DateOnly? ShippedDate { get; init; }

    public Customer? Customer { get; init; }
    public ICollection<OrderDetail> OrderDetails { get; init; } = [];
}
