using BusinessLogicLayer.DTO;
using DataAccessLayer.Entities;

namespace BusinessLogicLayer.Mappers;

internal static class ProductMapper
{
    public static ProductResponse ToResponse(this Product p) =>
        new(p.ProductID, p.ProductName, p.Category, p.UnitPrice, p.QuantityInStock);

    public static Product ToEntity(this ProductAddRequest r) => new()
    {
        ProductID = Guid.NewGuid(),
        ProductName = r.ProductName.Trim(),
        Category = r.Category.Trim(),
        UnitPrice = r.UnitPrice,
        QuantityInStock = r.QuantityInStock,
    };

    public static Product ToEntity(this ProductUpdateRequest r) => new()
    {
        ProductID = r.ProductID,
        ProductName = r.ProductName.Trim(),
        Category = r.Category.Trim(),
        UnitPrice = r.UnitPrice,
        QuantityInStock = r.QuantityInStock,
    };
}
