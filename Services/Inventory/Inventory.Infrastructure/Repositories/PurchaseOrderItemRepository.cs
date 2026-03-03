using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Inventory.Infrastructure.Repositories
{
    public class PurchaseOrderItemRepository : IPurchaseOrderItemRepository
    {
        private readonly InventoryDbContext _context;

        public PurchaseOrderItemRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public Task<IEnumerable<PurchaseOrderItem>> GetAllAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}
