using FluentValidation;
using Inventory.Application.DTOs;

namespace Inventory.Application.Validations.DeliveryOrder;

public class DeliveryOrderItemUpsertDtoValidator : AbstractValidator<DeliveryOrderItemUpsertDto>
{
    public DeliveryOrderItemUpsertDtoValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage(DeliveryOrderValidationRules.ProductIdInvalid);

        RuleFor(x => x.UomId)
            .GreaterThan(0).WithMessage(DeliveryOrderValidationRules.UomIdInvalid);

        RuleFor(x => x.PlannedQty)
            .GreaterThan(0).WithMessage(DeliveryOrderValidationRules.PlannedQtyInvalid)
            .Must(v => decimal.Round(v, 3, MidpointRounding.AwayFromZero) == v)
            .WithMessage(DeliveryOrderValidationRules.QtyScaleInvalid)
            .Must(v => Math.Abs(v) <= DeliveryOrderValidationRules.MaxQtyValue)
            .WithMessage(DeliveryOrderValidationRules.QtyPrecisionInvalid);

        RuleFor(x => x.LotId)
            .Must(v => !v.HasValue || v.Value > 0)
            .WithMessage(DeliveryOrderValidationRules.LotIdInvalid);

        RuleFor(x => x.FromLocationId)
            .Must(v => !v.HasValue || v.Value > 0)
            .WithMessage(DeliveryOrderValidationRules.ItemFromLocationIdInvalid);

        RuleFor(x => x.ToLocationId)
            .Must(v => !v.HasValue || v.Value > 0)
            .WithMessage(DeliveryOrderValidationRules.ItemToLocationIdInvalid);
    }
}
