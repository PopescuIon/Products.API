using BusinessLogicLayer.Enums;

namespace BusinessLogicLayer.DTO;

public record ProductUpdateRequest(Guid ProductID, string ProductName, CategoryOptions? Category, double? UnitPrice, int? QuantityInStock);
