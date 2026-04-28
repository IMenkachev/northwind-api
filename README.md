# Northwind Traders Customer API

Small internal back-end service for looking up Northwind customers and reviewing summarized order history.

## Tech stack

- ASP.NET Core Minimal API
- EF Core with SQLite
- Vertical slice organization per use case
- xUnit tests

## Run locally

```powershell
dotnet restore
dotnet run --project .\Northwind.Api
```

Open the React customer lookup UI at the root URL shown by `dotnet run`.
Swagger is available at `/swagger`.

The API creates and seeds `Northwind.Api/Data/northwind.db` on startup when the database is empty.

## Endpoints

```http
GET /api/customers
GET /api/customers?search=alf
GET /api/customers?search=ALFKI
GET /api/customers/{customerId}
```

## Front end

The lightweight React UI is served from `Northwind.Api/wwwroot`. It has no database access and communicates with the back end exclusively through the HTTP endpoints above. The customer search field filters by customer ID, company name, or contact name.

To keep the submission small and avoid adding a Node build pipeline for a simple internal tool, React is loaded from a CDN in `index.html`. In a production version, I would move this to a normal Vite/TypeScript build with pinned npm dependencies.

## Tests

```powershell
dotnet test .\Northwind.Tests
```

## Design notes and trade-offs

I used Minimal API plus vertical slices because the requested behavior is focused: customer overview and customer detail. This keeps the HTTP surface small while still separating each use case into its own endpoint, handler, and response models.

EF entities are not returned directly from the API. Handlers project to response DTOs so the database shape remains internal and each query returns only the fields needed by the client.

Order total is calculated as `UnitPrice * Quantity * (1 - Discount)`, matching the Northwind order detail model. `ProductCount` means the number of distinct product lines in the order, not the sum of units, because the requirement asks for the number of products included in the order.

The repository includes a small seed dataset based on the Microsoft Northwind sample schema and classic sample records. With more time, I would import the full official Northwind dataset via a migration or SQL script, add paging for the customer list, and add integration tests at the HTTP boundary.

## AI usage

AI was used to discuss the architecture and generate the initial implementation. Prompt summary:

- Analyze the assessment requirements and propose three suitable architectures with pros and cons.
- Use Minimal API and Vertical Slice, without MediatR or heavy Clean Architecture.
- Implement the selected approach with tests and a README.
