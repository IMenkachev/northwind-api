using Microsoft.EntityFrameworkCore;
using Northwind.Api.Data;
using Northwind.Api.Features.Customers.GetCustomerDetail;
using Northwind.Api.Features.Customers.GetCustomers;
using Northwind.Api.Swagger;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
    options.OperationFilter<CustomerSearchParameterDescriptionFilter>());

builder.Services.AddDbContext<NorthwindDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Northwind")
        ?? "Data Source=Data/northwind.db"));

builder.Services.AddScoped<GetCustomersHandler>();
builder.Services.AddScoped<GetCustomerDetailHandler>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<NorthwindDbContext>();
    db.Database.EnsureCreated();
    NorthwindSeedData.Seed(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => Results.Redirect("/swagger"));

app.MapGetCustomers();
app.MapGetCustomerDetail();

app.Run();
