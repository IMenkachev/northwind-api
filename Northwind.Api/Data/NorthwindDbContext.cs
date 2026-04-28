using Microsoft.EntityFrameworkCore;
using Northwind.Api.Data.Entities;

namespace Northwind.Api.Data;

public sealed class NorthwindDbContext(DbContextOptions<NorthwindDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(customer => customer.Id);
            entity.Property(customer => customer.Id).HasMaxLength(5);
            entity.Property(customer => customer.CompanyName).HasMaxLength(40);
            entity.HasMany(customer => customer.Orders)
                .WithOne(order => order.Customer)
                .HasForeignKey(order => order.CustomerId);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(order => order.Id);
            entity.HasMany(order => order.OrderDetails)
                .WithOne(detail => detail.Order)
                .HasForeignKey(detail => detail.OrderId);
        });

        modelBuilder.Entity<OrderDetail>(entity =>
        {
            entity.HasKey(detail => new { detail.OrderId, detail.ProductId });
            entity.Property(detail => detail.UnitPrice).HasColumnType("decimal(18,2)");
        });
    }
}
