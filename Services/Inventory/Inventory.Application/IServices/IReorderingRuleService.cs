using Inventory.Application.DTOs;
using Inventory.Application.DTOs.Common;
using Inventory.Application.DTOs.ReorderingRule;

namespace Inventory.Application.IServices
{
    public interface IReorderingRuleService
    {
        Task<PagedResultDto<ReOrderingRuleDto>> GetPaginatedAsync(int page, int pageSize, bool? isActive = null, string? search = null, int? productWarehouseId = null);
        Task<ReOrderingRuleDto> CreateReOrderingRuleAsync(CreateReorderingRuleRequest request);
        Task<bool> DeleteReOrderingRuleAsync(int productWarehouseId);
        Task<bool> ReActivateReOrderingRuleAsync(int productWarehouseId);
        Task<ReOrderingRuleDto> UpdaReOrOrderingRuleAsync(UpdateReorderingRuleRequest request, int productWarehouseId);
    }
}
