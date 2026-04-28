using Northwind.Api.Features.Customers.GetCustomerDetail;

namespace Northwind.Tests.Customers;

public sealed class GetCustomerDetailHandlerTests
{
    [Fact]
    public async Task HandleAsync_ReturnsOrderTotalsAndProductCounts()
    {
        await using var fixture = await NorthwindTestDatabase.CreateAsync();
        var handler = new GetCustomerDetailHandler(fixture.Db);

        var customer = await handler.HandleAsync("alfki");

        Assert.NotNull(customer);
        Assert.Equal("ALFKI", customer.Id);

        var order = Assert.Single(customer.Orders, order => order.Id == 10643);
        Assert.Equal(814.50m, order.TotalValue);
        Assert.Equal(3, order.ProductCount);
    }

    [Fact]
    public async Task HandleAsync_ReturnsNullForUnknownCustomer()
    {
        await using var fixture = await NorthwindTestDatabase.CreateAsync();
        var handler = new GetCustomerDetailHandler(fixture.Db);

        var customer = await handler.HandleAsync("NOPE");

        Assert.Null(customer);
    }
}
