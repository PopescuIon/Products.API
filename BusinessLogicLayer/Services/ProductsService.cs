using System.Linq.Expressions;
using BusinessLogicLayer.DTO;
using BusinessLogicLayer.Mappers;
using BusinessLogicLayer.ServiceContracts;
using DataAccessLayer.Entities;
using DataAccessLayer.RepositoryContracts;

namespace BusinessLogicLayer.Services;

public class ProductsService(IProductsRepository repository) : IProductsService
{
    public async Task<IReadOnlyList<ProductResponse>> GetProducts(CancellationToken ct = default) =>
        (await repository.GetProducts(ct)).Select(p => p.ToResponse()).ToList();

    public async Task<IReadOnlyList<ProductResponse>> GetProductsByCondition(Expression<Func<Product, bool>> condition, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(condition);
        return (await repository.GetProductsByCondition(condition, ct)).Select(p => p.ToResponse()).ToList();
    }

    public async Task<ProductResponse?> GetProductByCondition(Expression<Func<Product, bool>> condition, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(condition);
        return (await repository.GetProductByCondition(condition, ct))?.ToResponse();
    }

    public async Task<ProductResponse> AddProduct(ProductAddRequest request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var added = await repository.AddProduct(request.ToEntity(), ct);
        return added.ToResponse();
    }

    public async Task<ProductResponse?> UpdateProduct(ProductUpdateRequest request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var updated = await repository.UpdateProduct(request.ToEntity(), ct);
        return updated?.ToResponse();
    }

    public Task<bool> DeleteProduct(Guid productId, CancellationToken ct = default) =>
        repository.DeleteProduct(productId, ct);
}
