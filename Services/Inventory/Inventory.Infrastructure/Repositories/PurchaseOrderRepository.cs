using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Inventory.Infrastructure.Repositories
{
    public class PurchaseOrderRepository : IPurchaseOrderRepository
    {
        private readonly InventoryDbContext _context;

        public PurchaseOrderRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public Task<IEnumerable<PurchaseOrder>> GetAllAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}
