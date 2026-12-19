using System.Linq.Expressions;
using BusinessLogicLayer.DTO;
using DataAccessLayer.Entities;

namespace BusinessLogicLayer.ServiceContracts;

public interface IProductsService
{
    /// <summary>Retrieves all products.</summary>
    Task<IReadOnlyList<ProductResponse>> GetProducts(CancellationToken ct = default);

    /// <summary>Retrieves all products that match the condition.</summary>
    Task<IReadOnlyList<ProductResponse>> GetProductsByCondition(Expression<Func<Product, bool>> condition, CancellationToken ct = default);

    /// <summary>Retrieves the first product that matches the condition, or null if none does.</summary>
    Task<ProductResponse?> GetProductByCondition(Expression<Func<Product, bool>> condition, CancellationToken ct = default);

    /// <summary>Adds a new product. The request is expected to be validated already.</summary>
    Task<ProductResponse> AddProduct(ProductAddRequest request, CancellationToken ct = default);

    /// <summary>Updates an existing product; returns null if it does not exist. The request is expected to be validated already.</summary>
    Task<ProductResponse?> UpdateProduct(ProductUpdateRequest request, CancellationToken ct = default);

    /// <summary>Deletes a product; returns true if it existed.</summary>
    Task<bool> DeleteProduct(Guid productId, CancellationToken ct = default);
}
