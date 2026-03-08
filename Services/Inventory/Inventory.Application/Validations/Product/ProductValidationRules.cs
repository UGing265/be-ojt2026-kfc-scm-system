using FluentValidation;

namespace Inventory.Application.Validations.Product;

public static class ProductValidationRules
{
    public const int MaxTextLength = 255;
    public const decimal MaxMoneyValue = 9999999999999999.99m; // decimal(18,2)

    public const string NameRequired = "Name is required.";
    public const string NameMaxLength = "Name must not exceed 255 characters.";
    public const string CodeRequired = "Code is required.";
    public const string CodeMaxLength = "Code must not exceed 255 characters.";
    public const string ProductTypeMaxLength = "ProductType must not exceed 255 characters.";

    public const string BaseUomInvalid = "BaseUomId must be greater than 0.";
    public const string PurchaseUomInvalid = "PurchaseUomId must be greater than 0 when provided.";
    public const string CategoryInvalid = "CategoryId must be greater than 0 when provided.";

    public const string MoneyNegativeInvalid = "{PropertyName} cannot be negative.";
    public const string MoneyScaleInvalid = "{PropertyName} supports up to 2 decimal places.";
    public const string MoneyPrecisionInvalid = "{PropertyName} exceeds database precision decimal(18,2).";

    public static IRuleBuilderOptions<T, decimal?> MoneyRule<T>(this IRuleBuilder<T, decimal?> rule)
    {
        return rule
            .Must(value => !value.HasValue || value.Value >= 0)
            .WithMessage(MoneyNegativeInvalid)
            .Must(value => !value.HasValue || decimal.Round(value.Value, 2, MidpointRounding.AwayFromZero) == value.Value)
            .WithMessage(MoneyScaleInvalid)
            .Must(value => !value.HasValue || Math.Abs(value.Value) <= MaxMoneyValue)
            .WithMessage(MoneyPrecisionInvalid);
    }
}
