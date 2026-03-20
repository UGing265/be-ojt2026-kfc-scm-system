using Inventory.Application.DTOs;
using Inventory.Application.DTOs.Common;
using Inventory.Application.DTOs.ReorderingRule;

namespace Inventory.Application.IServices
{
    public interface IReorderingRuleService
    {
        Task<PagedResultDto<ReOrderingRuleDto>> GetPaginatedAsync(int page, int pageSize, bool? isActive = null, string? search = null, int? locationId = null);
        Task<ReOrderingRuleDto> CreateReOrderingRuleAsync(CreateReorderingRuleRequest request);
        Task<bool> DeleteReOrderingRuleAsync(int locationId, int productId);
        Task<bool> ReActivateReOrderingRuleAsync(int locationId, int productId);
        Task<ReOrderingRuleDto> UpdaReOrOrderingRuleAsync(UpdateReorderingRuleRequest request, int locationId, int productId);
        Task<List<ReOrderingRuleDto>> GetReOrderingRuleByLocationIdAsync(int locationId);
    }
}
