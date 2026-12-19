using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Context;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");
            entity.HasKey(p => p.ProductID);
            entity.Property(p => p.ProductName).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Category).IsRequired().HasMaxLength(50);
        });

        modelBuilder.Entity<Product>().HasData(
            new Product { ProductID = Guid.Parse("8f3c6b1e-2a4d-4c1f-9b7e-1d2a3c4b5e6f"), ProductName = "Laptop", Category = "Electronics", UnitPrice = 1299.99, QuantityInStock = 25 },
            new Product { ProductID = Guid.Parse("1a2b3c4d-5e6f-4a1b-8c2d-3e4f5a6b7c8d"), ProductName = "Office Chair", Category = "Furniture", UnitPrice = 189.50, QuantityInStock = 40 },
            new Product { ProductID = Guid.Parse("9e8d7c6b-5a4f-4e3d-ac2b-1f0e9d8c7b6a"), ProductName = "Coffee Beans 1kg", Category = "Groceries", UnitPrice = 24.90, QuantityInStock = 120 });
    }
}
