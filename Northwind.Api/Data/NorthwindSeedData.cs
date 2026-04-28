using Northwind.Api.Data.Entities;

namespace Northwind.Api.Data;

public static class NorthwindSeedData
{
    public static void Seed(NorthwindDbContext db)
    {
        if (db.Customers.Any())
        {
            return;
        }

        db.Customers.AddRange(
            new Customer
            {
                Id = "ALFKI",
                CompanyName = "Alfreds Futterkiste",
                ContactName = "Maria Anders",
                ContactTitle = "Sales Representative",
                Address = "Obere Str. 57",
                City = "Berlin",
                PostalCode = "12209",
                Country = "Germany",
                Phone = "030-0074321"
            },
            new Customer
            {
                Id = "ANATR",
                CompanyName = "Ana Trujillo Emparedados y helados",
                ContactName = "Ana Trujillo",
                ContactTitle = "Owner",
                Address = "Avda. de la Constitucion 2222",
                City = "Mexico D.F.",
                PostalCode = "05021",
                Country = "Mexico",
                Phone = "(5) 555-4729"
            },
            new Customer
            {
                Id = "AROUT",
                CompanyName = "Around the Horn",
                ContactName = "Thomas Hardy",
                ContactTitle = "Sales Representative",
                Address = "120 Hanover Sq.",
                City = "London",
                PostalCode = "WA1 1DP",
                Country = "UK",
                Phone = "(171) 555-7788"
            },
            new Customer
            {
                Id = "BERGS",
                CompanyName = "Berglunds snabbkop",
                ContactName = "Christina Berglund",
                ContactTitle = "Order Administrator",
                Address = "Berguvsvagen 8",
                City = "Lulea",
                PostalCode = "S-958 22",
                Country = "Sweden",
                Phone = "0921-12 34 65"
            },
            new Customer
            {
                Id = "BLAUS",
                CompanyName = "Blauer See Delikatessen",
                ContactName = "Hanna Moos",
                ContactTitle = "Sales Representative",
                Address = "Forsterstr. 57",
                City = "Mannheim",
                PostalCode = "68306",
                Country = "Germany",
                Phone = "0621-08460"
            });

        db.Orders.AddRange(
            new Order { Id = 10643, CustomerId = "ALFKI", OrderDate = new DateOnly(1997, 8, 25), RequiredDate = new DateOnly(1997, 9, 22), ShippedDate = new DateOnly(1997, 9, 2) },
            new Order { Id = 10692, CustomerId = "ALFKI", OrderDate = new DateOnly(1997, 10, 3), RequiredDate = new DateOnly(1997, 10, 31), ShippedDate = new DateOnly(1997, 10, 13) },
            new Order { Id = 10702, CustomerId = "ALFKI", OrderDate = new DateOnly(1997, 10, 13), RequiredDate = new DateOnly(1997, 11, 24), ShippedDate = new DateOnly(1997, 10, 21) },
            new Order { Id = 10308, CustomerId = "ANATR", OrderDate = new DateOnly(1996, 9, 18), RequiredDate = new DateOnly(1996, 10, 16), ShippedDate = new DateOnly(1996, 9, 24) },
            new Order { Id = 10625, CustomerId = "ANATR", OrderDate = new DateOnly(1997, 8, 8), RequiredDate = new DateOnly(1997, 9, 5), ShippedDate = new DateOnly(1997, 8, 14) },
            new Order { Id = 10355, CustomerId = "AROUT", OrderDate = new DateOnly(1996, 11, 15), RequiredDate = new DateOnly(1996, 12, 13), ShippedDate = new DateOnly(1996, 11, 20) },
            new Order { Id = 10278, CustomerId = "BERGS", OrderDate = new DateOnly(1996, 8, 12), RequiredDate = new DateOnly(1996, 9, 9), ShippedDate = new DateOnly(1996, 8, 16) });

        db.OrderDetails.AddRange(
            new OrderDetail { OrderId = 10643, ProductId = 28, UnitPrice = 45.60m, Quantity = 15, Discount = 0.25m },
            new OrderDetail { OrderId = 10643, ProductId = 39, UnitPrice = 18.00m, Quantity = 21, Discount = 0.25m },
            new OrderDetail { OrderId = 10643, ProductId = 46, UnitPrice = 12.00m, Quantity = 2, Discount = 0.25m },
            new OrderDetail { OrderId = 10692, ProductId = 63, UnitPrice = 43.90m, Quantity = 20, Discount = 0 },
            new OrderDetail { OrderId = 10692, ProductId = 71, UnitPrice = 21.50m, Quantity = 2, Discount = 0 },
            new OrderDetail { OrderId = 10702, ProductId = 3, UnitPrice = 10.00m, Quantity = 6, Discount = 0 },
            new OrderDetail { OrderId = 10702, ProductId = 76, UnitPrice = 18.00m, Quantity = 15, Discount = 0 },
            new OrderDetail { OrderId = 10308, ProductId = 69, UnitPrice = 28.80m, Quantity = 1, Discount = 0 },
            new OrderDetail { OrderId = 10308, ProductId = 70, UnitPrice = 12.00m, Quantity = 5, Discount = 0 },
            new OrderDetail { OrderId = 10625, ProductId = 14, UnitPrice = 23.25m, Quantity = 3, Discount = 0 },
            new OrderDetail { OrderId = 10355, ProductId = 24, UnitPrice = 4.50m, Quantity = 25, Discount = 0 },
            new OrderDetail { OrderId = 10355, ProductId = 57, UnitPrice = 19.50m, Quantity = 25, Discount = 0 },
            new OrderDetail { OrderId = 10278, ProductId = 44, UnitPrice = 15.50m, Quantity = 16, Discount = 0 },
            new OrderDetail { OrderId = 10278, ProductId = 59, UnitPrice = 44.00m, Quantity = 15, Discount = 0 });

        db.SaveChanges();
    }
}
