using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Inventory.Infrastructure.Repositories
{
    public class InventoryAdjustmentItemRepository : IInventoryAdjustmentItemRepository
    {
        private readonly InventoryDbContext _context;

        public InventoryAdjustmentItemRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public Task<IEnumerable<InventoryAdjustmentItem>> GetAllAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}
