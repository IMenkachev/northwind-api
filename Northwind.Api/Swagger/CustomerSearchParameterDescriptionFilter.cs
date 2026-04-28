using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Northwind.Api.Swagger;

public sealed class CustomerSearchParameterDescriptionFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (!string.Equals(context.ApiDescription.RelativePath, "api/customers", StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(context.ApiDescription.HttpMethod, "GET", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var searchParameter = operation.Parameters.FirstOrDefault(parameter => parameter.Name == "search");
        if (searchParameter is not null)
        {
            searchParameter.Description = "Search by customer ID, company, or contact name.";
        }
    }
}
