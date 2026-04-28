namespace Northwind.Api.Data.Entities;

public sealed class OrderDetail
{
    public int OrderId { get; init; }
    public int ProductId { get; init; }
    public decimal UnitPrice { get; init; }
    public short Quantity { get; init; }
    public decimal Discount { get; init; }

    public Order? Order { get; init; }
}
