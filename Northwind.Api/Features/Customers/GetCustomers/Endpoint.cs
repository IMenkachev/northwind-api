namespace Northwind.Api.Features.Customers.GetCustomers;

public static class Endpoint
{
    public static IEndpointRouteBuilder MapGetCustomers(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/customers", async (string? search, GetCustomersHandler handler, CancellationToken cancellationToken) =>
            Results.Ok(await handler.HandleAsync(search, cancellationToken)))
            .WithName("GetCustomers")
            .WithSummary("Returns customers with the number of orders they have placed. The optional search query filters by customer ID, company, or contact name.")
            .Produces<IReadOnlyList<CustomerOverviewResponse>>();

        return app;
    }
}
