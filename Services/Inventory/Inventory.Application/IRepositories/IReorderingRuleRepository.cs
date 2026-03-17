using Inventory.Domain.Entities;
using System.Collections.Generic;

namespace Inventory.Application.IRepositories
{
    public interface IReorderingRuleRepository
    {
        Task<(IEnumerable<ReorderingRule> Items, int TotalCount)> GetPaginatedAsync(int page, int pageSize, bool? isActive = null, string? search = null, int? locationId = null);
        Task<ReorderingRule> CreateReOrderingRuleAsync(ReorderingRule request);
        Task<ReorderingRule> UpdateReOrderingRuleAsync(ReorderingRule request);
        Task<ReorderingRule?> DeleteReorderingRuleAsync(int locationId, int productId);
        Task<ReorderingRule?> ReActivateReOrderingRuleAsync(int locationId, int productId);
        Task<List<ReorderingRule>> GetReOrderingRuleByLocationIdAsync(int locationId);
        Task<List<ReorderingRule>> GetInActiveReOrderingRuleAsync();
        Task<ReorderingRule?> CheckExistingReorderRuleAsync(int locationId, int productId);
        Task<ReorderingRule?> GetActiveReorderingRuleAsync(int locationId, int productId);
    }
}
