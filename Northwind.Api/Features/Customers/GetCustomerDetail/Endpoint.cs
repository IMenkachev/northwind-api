namespace Northwind.Api.Features.Customers.GetCustomerDetail;

public static class Endpoint
{
    public static IEndpointRouteBuilder MapGetCustomerDetail(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/customers/{customerId}", async (string customerId, GetCustomerDetailHandler handler, CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(customerId, cancellationToken);
            return result is null ? Results.NotFound() : Results.Ok(result);
        })
        .WithName("GetCustomerDetail")
        .WithSummary("Returns a customer with summarized order history.")
        .Produces<CustomerDetailResponse>()
        .Produces(StatusCodes.Status404NotFound);

        return app;
    }
}
