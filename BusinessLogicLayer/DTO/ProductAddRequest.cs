using BusinessLogicLayer.Enums;

namespace BusinessLogicLayer.DTO;

public record ProductAddRequest(string ProductName, CategoryOptions? Category, double? UnitPrice, int? QuantityInStock);
