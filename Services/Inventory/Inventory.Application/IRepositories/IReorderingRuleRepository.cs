using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories
{
    public interface IReorderingRuleRepository
    {
        Task<(IEnumerable<ReorderingRule> Items, int TotalCount)> GetPaginatedAsync(int page, int pageSize, bool? isActive = null, string? search = null, int? productWarehouseId = null);
        Task<ReorderingRule> CreateReOrderingRuleAsync(ReorderingRule request);
        Task<ReorderingRule> UpdateReOrderingRuleAsync(ReorderingRule request);
        Task<ReorderingRule?> DeleteReorderingRuleAsync(int productWarehouseId);
        Task<ReorderingRule?> ReActivateReOrderingRuleAsync(int productWarehouseId);
        Task<ReorderingRule?> CheckExistingReorderRuleAsync(int productWarehouseId);
        Task<ReorderingRule?> GetActiveReorderingRuleAsync(int productWarehouseId);
    }
}
