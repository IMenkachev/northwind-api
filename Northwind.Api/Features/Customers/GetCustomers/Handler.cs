using Microsoft.EntityFrameworkCore;
using Northwind.Api.Data;

namespace Northwind.Api.Features.Customers.GetCustomers;

public sealed class GetCustomersHandler(NorthwindDbContext db)
{
    public async Task<IReadOnlyList<CustomerOverviewResponse>> HandleAsync(string? search, CancellationToken cancellationToken = default)
    {
        var query = db.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim().ToLower();
            query = query.Where(customer =>
                customer.Id.ToLower().Contains(normalizedSearch) ||
                customer.CompanyName.ToLower().Contains(normalizedSearch) ||
                (customer.ContactName != null && customer.ContactName.ToLower().Contains(normalizedSearch)));
        }

        return await query
            .OrderBy(customer => customer.CompanyName)
            .Select(customer => new CustomerOverviewResponse(
                customer.Id,
                customer.CompanyName,
                customer.ContactName,
                customer.Country,
                customer.Orders.Count))
            .ToListAsync(cancellationToken);
    }
}
