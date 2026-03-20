using FluentValidation;
using Inventory.Application.DTOs;
using Inventory.Application.Validations;

namespace Inventory.Application.Validations.Product;

public class UpdateProductDtoValidator : AbstractValidator<UpdateProductDto>
{
    public UpdateProductDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(ValidationRules.NameRequired)
            .MaximumLength(ValidationRules.MaxTextLength).WithMessage(ValidationRules.NameMaxLength)
            .When(x => x.Name is not null);

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage(ValidationRules.CodeRequired)
            .MaximumLength(ValidationRules.MaxTextLength).WithMessage(ValidationRules.CodeMaxLength)
            .When(x => x.Code is not null);

        RuleFor(x => x.ProductType)
            .MaximumLength(ValidationRules.MaxTextLength)
            .When(x => x.ProductType is not null && !string.IsNullOrWhiteSpace(x.ProductType))
            .WithMessage(ValidationRules.ProductTypeMaxLength);

        RuleFor(x => x.BaseUomId)
            .Must(v => !v.HasValue || v.Value > 0)
            .WithMessage(ValidationRules.BaseUomInvalid);

        RuleFor(x => x.PurchaseUomId)
            .Must(v => !v.HasValue || v.Value > 0)
            .WithMessage(ValidationRules.PurchaseUomInvalid);

        RuleFor(x => x.CategoryId)
            .Must(v => !v.HasValue || v.Value > 0)
            .WithMessage(ValidationRules.CategoryInvalid);

        RuleFor(x => x.SalePrice)
            .MoneyRule();

        RuleFor(x => x.StockPrice)
            .MoneyRule();
    }
}
