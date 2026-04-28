using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Northwind.Api.Data;
using Northwind.Api.Features.Customers.GetCustomers;

namespace Northwind.Tests.Customers;

public sealed class GetCustomersHandlerTests
{
    [Fact]
    public async Task HandleAsync_ReturnsCustomersWithOrderCounts()
    {
        await using var fixture = await NorthwindTestDatabase.CreateAsync();
        var handler = new GetCustomersHandler(fixture.Db);

        var customers = await handler.HandleAsync("alf");

        var customer = Assert.Single(customers);
        Assert.Equal("ALFKI", customer.Id);
        Assert.Equal("Alfreds Futterkiste", customer.CompanyName);
        Assert.Equal(3, customer.OrderCount);
    }

    [Fact]
    public async Task HandleAsync_SearchesByCustomerId()
    {
        await using var fixture = await NorthwindTestDatabase.CreateAsync();
        var handler = new GetCustomersHandler(fixture.Db);

        var customers = await handler.HandleAsync("alfki");

        var customer = Assert.Single(customers);
        Assert.Equal("ALFKI", customer.Id);
    }
}

public sealed class NorthwindTestDatabase : IAsyncDisposable
{
    private readonly SqliteConnection _connection;

    private NorthwindTestDatabase(SqliteConnection connection, NorthwindDbContext db)
    {
        _connection = connection;
        Db = db;
    }

    public NorthwindDbContext Db { get; }

    public static async Task<NorthwindTestDatabase> CreateAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<NorthwindDbContext>()
            .UseSqlite(connection)
            .Options;

        var db = new NorthwindDbContext(options);
        await db.Database.EnsureCreatedAsync();
        NorthwindSeedData.Seed(db);

        return new NorthwindTestDatabase(connection, db);
    }

    public async ValueTask DisposeAsync()
    {
        await Db.DisposeAsync();
        await _connection.DisposeAsync();
    }
}
