using System.Linq.Expressions;
using DataAccessLayer.Entities;

namespace DataAccessLayer.RepositoryContracts;

public interface IProductsRepository
{
    /// <summary>Retrieves all products.</summary>
    Task<IEnumerable<Product>> GetProducts(CancellationToken ct = default);

    /// <summary>Retrieves all products that match the condition.</summary>
    Task<IEnumerable<Product>> GetProductsByCondition(Expression<Func<Product, bool>> condition, CancellationToken ct = default);

    /// <summary>Retrieves the first product that matches the condition, or null if none does.</summary>
    Task<Product?> GetProductByCondition(Expression<Func<Product, bool>> condition, CancellationToken ct = default);

    /// <summary>Adds a new product and returns it.</summary>
    Task<Product> AddProduct(Product product, CancellationToken ct = default);

    /// <summary>Updates an existing product; returns null if no product with that id exists.</summary>
    Task<Product?> UpdateProduct(Product product, CancellationToken ct = default);

    /// <summary>Deletes the product with the given id; returns true if it existed.</summary>
    Task<bool> DeleteProduct(Guid productId, CancellationToken ct = default);
}
