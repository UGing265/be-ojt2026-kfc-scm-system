using FluentValidation;
using Inventory.Application.DTOs;

namespace Inventory.Application.Validations.DeliveryOrder;

public class CreateDeliveryOrderDtoValidator : AbstractValidator<CreateDeliveryOrderDto>
{
    public CreateDeliveryOrderDtoValidator()
    {
        RuleFor(x => x.DocumentType)
            .NotEmpty().WithMessage(DeliveryOrderValidationRules.DocumentTypeRequired)
            .MaximumLength(DeliveryOrderValidationRules.MaxTextLength).WithMessage(DeliveryOrderValidationRules.DocumentTypeMaxLength)
            .Must(v => DeliveryOrderValidationRules.AllowedDocumentTypes.Contains(v))
            .WithMessage(DeliveryOrderValidationRules.DocumentTypeInvalid);

        RuleFor(x => x.ReferenceType)
            .MaximumLength(DeliveryOrderValidationRules.MaxTextLength)
            .When(x => !string.IsNullOrWhiteSpace(x.ReferenceType))
            .WithMessage(DeliveryOrderValidationRules.ReferenceTypeMaxLength);

        RuleFor(x => x.ReferenceId)
            .Must(v => !v.HasValue || v.Value > 0)
            .WithMessage(DeliveryOrderValidationRules.ReferenceIdInvalid);

        RuleFor(x => x.Origin)
            .MaximumLength(DeliveryOrderValidationRules.MaxTextLength)
            .When(x => !string.IsNullOrWhiteSpace(x.Origin))
            .WithMessage(DeliveryOrderValidationRules.OriginMaxLength);

        RuleFor(x => x.FromLocationId)
            .GreaterThan(0).WithMessage(DeliveryOrderValidationRules.FromLocationIdInvalid);

        RuleFor(x => x.ToLocationId)
            .Must(v => !v.HasValue || v.Value > 0)
            .WithMessage(DeliveryOrderValidationRules.ToLocationIdInvalid);

        RuleForEach(x => x.Items)
            .SetValidator(new DeliveryOrderItemUpsertDtoValidator());

        RuleFor(x => x.Items)
            .Must(items => items == null || items.Count <= 320)
            .WithMessage("A delivery order cannot have more than 320 items.");
    }
}
