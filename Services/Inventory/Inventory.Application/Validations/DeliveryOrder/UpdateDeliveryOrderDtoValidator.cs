using FluentValidation;
using Inventory.Application.DTOs;

namespace Inventory.Application.Validations.DeliveryOrder;

public class UpdateDeliveryOrderDtoValidator : AbstractValidator<UpdateDeliveryOrderDto>
{
    public UpdateDeliveryOrderDtoValidator()
    {
        RuleFor(x => x.ReferenceType)
            .MaximumLength(DeliveryOrderValidationRules.MaxTextLength)
            .When(x => x.ReferenceType is not null && !string.IsNullOrWhiteSpace(x.ReferenceType))
            .WithMessage(DeliveryOrderValidationRules.ReferenceTypeMaxLength);

        RuleFor(x => x.ReferenceId)
            .Must(v => !v.HasValue || v.Value > 0)
            .WithMessage(DeliveryOrderValidationRules.ReferenceIdInvalid);

        RuleFor(x => x.Origin)
            .MaximumLength(DeliveryOrderValidationRules.MaxTextLength)
            .When(x => x.Origin is not null && !string.IsNullOrWhiteSpace(x.Origin))
            .WithMessage(DeliveryOrderValidationRules.OriginMaxLength);

        RuleFor(x => x.FromLocationId)
            .Must(v => !v.HasValue || v.Value > 0)
            .WithMessage(DeliveryOrderValidationRules.FromLocationIdInvalid);

        RuleFor(x => x.ToLocationId)
            .Must(v => !v.HasValue || v.Value > 0)
            .WithMessage(DeliveryOrderValidationRules.ToLocationIdInvalid);
    }
}
