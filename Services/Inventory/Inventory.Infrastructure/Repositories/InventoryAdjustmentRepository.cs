using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Inventory.Infrastructure.Repositories
{
    public class InventoryAdjustmentRepository : IInventoryAdjustmentRepository
    {
        private readonly InventoryDbContext _context;

        public InventoryAdjustmentRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public Task<IEnumerable<InventoryAdjustment>> GetAllAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}
