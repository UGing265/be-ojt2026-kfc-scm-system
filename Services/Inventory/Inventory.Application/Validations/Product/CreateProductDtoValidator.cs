using FluentValidation;
using Inventory.Application.DTOs;

namespace Inventory.Application.Validations.Product;

public class CreateProductDtoValidator : AbstractValidator<CreateProductDto>
{
    public CreateProductDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(ProductValidationRules.NameRequired)
            .MaximumLength(ProductValidationRules.MaxTextLength).WithMessage(ProductValidationRules.NameMaxLength);

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage(ProductValidationRules.CodeRequired)
            .MaximumLength(ProductValidationRules.MaxTextLength).WithMessage(ProductValidationRules.CodeMaxLength);

        RuleFor(x => x.ProductType)
            .MaximumLength(ProductValidationRules.MaxTextLength)
            .When(x => !string.IsNullOrWhiteSpace(x.ProductType))
            .WithMessage(ProductValidationRules.ProductTypeMaxLength);

        RuleFor(x => x.BaseUomId)
            .GreaterThan(0).WithMessage(ProductValidationRules.BaseUomInvalid);

        RuleFor(x => x.PurchaseUomId)
            .Must(v => !v.HasValue || v.Value > 0)
            .WithMessage(ProductValidationRules.PurchaseUomInvalid);

        RuleFor(x => x.CategoryId)
            .Must(v => !v.HasValue || v.Value > 0)
            .WithMessage(ProductValidationRules.CategoryInvalid);

        RuleFor(x => x.SalePrice)
            .MoneyRule();

        RuleFor(x => x.StockPrice)
            .MoneyRule();
    }
}
