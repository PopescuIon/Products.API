using System.Linq.Expressions;
using AutoMapper;
using BusinessLogicLayer.DTO;
using BusinessLogicLayer.ServiceContracts;
using DataAccessLayer.Entities;
using DataAccessLayer.RepositoryContracts;
using FluentValidation;

namespace BusinessLogicLayer.Services;

public class ProductsService(
    IProductsRepository repository,
    IMapper mapper,
    IValidator<ProductAddRequest> addValidator,
    IValidator<ProductUpdateRequest> updateValidator)  : IProductsService
{
    public async Task<IReadOnlyList<ProductResponse>> GetProducts(CancellationToken ct = default) =>
        mapper.Map<List<ProductResponse>>(await repository.GetProducts(ct));

    public async Task<IReadOnlyList<ProductResponse>> GetProductsByCondition(Expression<Func<Product, bool>> condition, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(condition);
        return mapper.Map<List<ProductResponse>>(await repository.GetProductsByCondition(condition, ct));
    }

    public async Task<ProductResponse?> GetProductByCondition(Expression<Func<Product, bool>> condition, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(condition);
        var product = await repository.GetProductByCondition(condition, ct);
        return product is null ? null : mapper.Map<ProductResponse>(product);
    }

    public async Task<ProductResponse> AddProduct(ProductAddRequest request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await addValidator.ValidateAndThrowAsync(request, ct);

        var added = await repository.AddProduct(mapper.Map<Product>(request), ct);
        return mapper.Map<ProductResponse>(added);
    }

    public async Task<ProductResponse?> UpdateProduct(ProductUpdateRequest request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await updateValidator.ValidateAndThrowAsync(request, ct);

        var updated = await repository.UpdateProduct(mapper.Map<Product>(request), ct);
        return updated is null ? null : mapper.Map<ProductResponse>(updated);
    }

    public Task<bool> DeleteProduct(Guid productId, CancellationToken ct = default) =>
        repository.DeleteProduct(productId, ct);
}
