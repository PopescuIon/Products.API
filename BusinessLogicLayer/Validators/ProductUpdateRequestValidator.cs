using BusinessLogicLayer.DTO;
using BusinessLogicLayer.Enums;
using FluentValidation;

namespace BusinessLogicLayer.Validators;

public class ProductUpdateRequestValidator : AbstractValidator<ProductUpdateRequest>
{
    public ProductUpdateRequestValidator()
    {
        RuleFor(r => r.ProductID)
            .NotEmpty().WithMessage("Product ID is required.");

        RuleFor(r => r.ProductName)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(100).WithMessage("Product name must be at most 100 characters.");

        RuleFor(r => r.Category)
            .NotNull().WithMessage("Category is required.")
            .IsInEnum().WithMessage($"Category must be one of: {string.Join(", ", Enum.GetNames<CategoryOptions>())}.");

        // Both are optional (nullable); a null value skips the check.
        RuleFor(r => r.UnitPrice)
            .InclusiveBetween(0, double.MaxValue).WithMessage("Unit price must be between 0 and the maximum double value.");

        RuleFor(r => r.QuantityInStock)
            .InclusiveBetween(0, int.MaxValue).WithMessage($"Quantity in stock must be between 0 and {int.MaxValue}.");
    }
}
