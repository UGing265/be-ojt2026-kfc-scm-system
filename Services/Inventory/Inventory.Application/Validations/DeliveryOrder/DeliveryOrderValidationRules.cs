using FluentValidation;

namespace Inventory.Application.Validations.DeliveryOrder;

public static class DeliveryOrderValidationRules
{
    public const int MaxTextLength = 255;

    // ── Document-level messages ──
    public const string DocumentTypeRequired = "DocumentType is required.";
    public const string DocumentTypeMaxLength = "DocumentType must not exceed 255 characters.";
    public const string DocumentTypeInvalid = "DocumentType must be 'delivery' or 'transfer'.";

    public const string ReferenceTypeMaxLength = "ReferenceType must not exceed 255 characters.";
    public const string ReferenceIdInvalid = "ReferenceId must be greater than 0 when provided.";

    public const string OriginMaxLength = "Origin must not exceed 255 characters.";

    public const string FromLocationIdRequired = "FromLocationId is required.";
    public const string FromLocationIdInvalid = "FromLocationId must be greater than 0.";
    public const string ToLocationIdInvalid = "ToLocationId must be greater than 0 when provided.";

    // ── Item-level messages ──
    public const string ProductIdRequired = "ProductId is required.";
    public const string ProductIdInvalid = "ProductId must be greater than 0.";

    public const string UomIdRequired = "UomId is required.";
    public const string UomIdInvalid = "UomId must be greater than 0.";

    public const string PlannedQtyRequired = "PlannedQty is required.";
    public const string PlannedQtyInvalid = "PlannedQty must be greater than 0.";

    public const string LotIdInvalid = "LotId must be greater than 0 when provided.";
    public const string ItemFromLocationIdInvalid = "FromLocationId must be greater than 0 when provided.";
    public const string ItemToLocationIdInvalid = "ToLocationId must be greater than 0 when provided.";

    // ── Quantity-related messages and rules ──
    public const decimal MaxQtyValue = 999_999_999_999_999.999M; // Corresponds to decimal(18,3)
    public const string QtyNegativeInvalid = "Quantity must be greater than or equal to 0.";
    public const string QtyScaleInvalid = "Quantity must not have more than 3 decimal places.";
    public const string QtyPrecisionInvalid = "Quantity exceeds the maximum allowed value.";

    public static IRuleBuilderOptions<T, decimal?> QtyRule<T>(this IRuleBuilder<T, decimal?> rule)
    {
        return rule
            .Must(value => !value.HasValue || value.Value >= 0)
            .WithMessage(QtyNegativeInvalid)
            .Must(value => !value.HasValue || decimal.Round(value.Value, 3, MidpointRounding.AwayFromZero) == value.Value)
            .WithMessage(QtyScaleInvalid)
            .Must(value => !value.HasValue || Math.Abs(value.Value) <= MaxQtyValue)
            .WithMessage(QtyPrecisionInvalid);
    }

    public static readonly string[] AllowedDocumentTypes = { "delivery", "transfer" };
}
