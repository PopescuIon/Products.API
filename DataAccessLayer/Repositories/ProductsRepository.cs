using System.Linq.Expressions;
using DataAccessLayer.Context;
using DataAccessLayer.Entities;
using DataAccessLayer.RepositoryContracts;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories;

public class ProductsRepository(ApplicationDbContext db) : IProductsRepository
{
    public async Task<IEnumerable<Product>> GetProducts(CancellationToken ct = default) =>
        await db.Products.AsNoTracking().OrderBy(p => p.ProductName).ToListAsync(ct);

    public async Task<IEnumerable<Product>> GetProductsByCondition(Expression<Func<Product, bool>> condition, CancellationToken ct = default) =>
        await db.Products.AsNoTracking().Where(condition).OrderBy(p => p.ProductName).ToListAsync(ct);

    public Task<Product?> GetProductByCondition(Expression<Func<Product, bool>> condition, CancellationToken ct = default) =>
        db.Products.AsNoTracking().FirstOrDefaultAsync(condition, ct);

    public async Task<Product> AddProduct(Product product, CancellationToken ct = default)
    {
        db.Products.Add(product);
        await db.SaveChangesAsync(ct);
        return product;
    }

    public async Task<Product?> UpdateProduct(Product product, CancellationToken ct = default)
    {
        var existing = await db.Products.FindAsync([product.ProductID], ct);
        if (existing is null) return null;

        existing.ProductName = product.ProductName;
        existing.Category = product.Category;
        existing.UnitPrice = product.UnitPrice;
        existing.QuantityInStock = product.QuantityInStock;

        await db.SaveChangesAsync(ct);
        return existing;
    }

    public async Task<bool> DeleteProduct(Guid productId, CancellationToken ct = default)
    {
        var existing = await db.Products.FindAsync([productId], ct);
        if (existing is null) return false;

        db.Products.Remove(existing);
        await db.SaveChangesAsync(ct);
        return true;
    }
}
