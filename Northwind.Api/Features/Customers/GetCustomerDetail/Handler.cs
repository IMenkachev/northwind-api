using Microsoft.EntityFrameworkCore;
using Northwind.Api.Data;

namespace Northwind.Api.Features.Customers.GetCustomerDetail;

public sealed class GetCustomerDetailHandler(NorthwindDbContext db)
{
    public async Task<CustomerDetailResponse?> HandleAsync(string customerId, CancellationToken cancellationToken = default)
    {
        var normalizedCustomerId = customerId.Trim().ToUpperInvariant();

        return await db.Customers
            .AsNoTracking()
            .Where(customer => customer.Id == normalizedCustomerId)
            .Select(customer => new CustomerDetailResponse(
                customer.Id,
                customer.CompanyName,
                customer.ContactName,
                customer.ContactTitle,
                customer.Address,
                customer.City,
                customer.Region,
                customer.PostalCode,
                customer.Country,
                customer.Phone,
                customer.Orders
                    .OrderByDescending(order => order.OrderDate)
                    .Select(order => new OrderSummaryResponse(
                        order.Id,
                        order.OrderDate,
                        (decimal)order.OrderDetails.Sum(detail => (double)detail.UnitPrice * detail.Quantity * (1 - (double)detail.Discount)),
                        order.OrderDetails.Count))
                    .ToList()))
            .SingleOrDefaultAsync(cancellationToken);
    }
}
