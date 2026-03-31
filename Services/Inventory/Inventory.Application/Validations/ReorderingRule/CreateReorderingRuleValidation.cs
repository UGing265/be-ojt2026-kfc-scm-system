using FluentValidation;
using Inventory.Application.DTOs.ReorderingRule;

namespace Inventory.Application.Validations.ReorderingRule;

public class CreateReorderingRuleValidation : AbstractValidator<CreateReorderingRuleRequest>
{
    public CreateReorderingRuleValidation()
    {
        RuleFor(x => x.ProductWarehouseId)
            .GreaterThan(0).WithMessage("ID của kho lưu sản phẩm phải lớn hơn 0");

        RuleFor(x => x.MinQty)
            .GreaterThanOrEqualTo(0).WithMessage("Số lượng tối thiểu phải lớn hơn hoặc bằng 0")
            .When(x => x.MinQty.HasValue);

        RuleFor(x => x.TriggerType)
            .NotEmpty().WithMessage("Loại kích hoạt là bắt buộc")
            .Must(BeValidTriggerType).WithMessage("Loại kích hoạt không hợp lệ (phải là 'Automatic' hoặc 'Manual')")
            .When(x => !string.IsNullOrEmpty(x.TriggerType));
    }

    private bool BeValidTriggerType(string triggerType)
    {
        return triggerType.Equals("Automatic", StringComparison.OrdinalIgnoreCase) ||
               triggerType.Equals("Manual", StringComparison.OrdinalIgnoreCase);
    }
}
