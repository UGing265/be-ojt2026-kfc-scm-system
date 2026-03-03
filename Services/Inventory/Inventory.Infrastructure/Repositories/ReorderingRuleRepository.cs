using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Inventory.Infrastructure.Repositories
{
    public class ReorderingRuleRepository : IReorderingRuleRepository
    {
        private readonly InventoryDbContext _context;

        public ReorderingRuleRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public Task<IEnumerable<ReorderingRule>> GetAllAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}
