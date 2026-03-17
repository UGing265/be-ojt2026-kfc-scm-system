using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Repositories
{
    public class ReorderingRuleRepository : IReorderingRuleRepository
    {
        private readonly InventoryDbContext _context;

        public ReorderingRuleRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<ReorderingRule> CreateReOrderingRuleAsync(ReorderingRule request)
        {
            await _context.ReorderingRules.AddAsync(request);
            return request;
        }

        //soft
        public async Task<ReorderingRule?> DeleteReorderingRuleAsync(int locationId, int productId)
        {
            var reOrder = await _context.ReorderingRules
                            .Where(r => r.LocationId == locationId && r.ProductId == productId)
                            .FirstOrDefaultAsync();
            if (reOrder == null)
            {
                return null;
            }
            
            reOrder.IsActive = false;
            _context.ReorderingRules.Update(reOrder);

            return reOrder;
        }

        public async Task<List<ReorderingRule>> GetInActiveReOrderingRuleAsync()
        {
            return await _context.ReorderingRules
                .Where(r => r.IsActive == false)
                .ToListAsync();
        }

        public async Task<List<ReorderingRule>> GetReOrderingRuleByLocationIdAsync(int locationId)
        {
            return await _context.ReorderingRules
                .Where(r => r.LocationId == locationId)
                .Where(r => r.IsActive == true)
                .ToListAsync();
        }

        public async Task<ReorderingRule?> ReActivateReOrderingRuleAsync(int locationId, int productId)
        {
            var reOrder = await _context.ReorderingRules
                .Where(r => r.LocationId == locationId && r.ProductId == productId)
                .FirstOrDefaultAsync();
            if (reOrder == null)
            {
                return null;
            }

            reOrder.IsActive = true;
            _context.ReorderingRules.Update(reOrder);

            return reOrder;
        }

        public async Task<ReorderingRule> UpdateReOrderingRuleAsync(ReorderingRule request)
        {
            _context.ReorderingRules.Update(request);
            return await Task.FromResult(request);

        }


        public async Task<ReorderingRule?> CheckExistingReorderRuleAsync(int locationId, int productId)
        {
            return await _context.ReorderingRules
                .Where(r => r.LocationId == locationId && r.ProductId == productId)
                .FirstOrDefaultAsync();
        }


        public async Task<ReorderingRule?> GetActiveReorderingRuleAsync(int locationId, int productId)
        {
            return await _context.ReorderingRules
                .Where(r => r.LocationId == locationId && r.ProductId == productId && r.IsActive == true)
                .FirstOrDefaultAsync();
        }

        public async Task<(IEnumerable<ReorderingRule> Items, int TotalCount)> GetPaginatedAsync(int page, int pageSize, bool? isActive = null, string? search = null, int? locationId = null)
        {
            var query = _context.ReorderingRules.Include(r => r.Product).Include(r => r.Location).AsQueryable();
            
            if (isActive.HasValue)
            {
                query = query.Where(r => r.IsActive == isActive.Value);
            }

            if (locationId.HasValue)
            {
                query = query.Where(r => r.LocationId == locationId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchTerm = search.Trim().ToLower();
                query = query.Where(r =>
                    (r.TriggerType != null && r.TriggerType.ToLower().Contains(searchTerm)) ||
                    (r.Product != null && r.Product.Name != null && r.Product.Name.ToLower().Contains(searchTerm)));
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(r => r.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
