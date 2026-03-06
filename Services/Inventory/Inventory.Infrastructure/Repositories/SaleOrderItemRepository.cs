using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Inventory.Infrastructure.Repositories
{
    public class SaleOrderItemRepository : ISaleOrderItemRepository
    {
        private readonly InventoryDbContext _context;

        public SaleOrderItemRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public Task<IEnumerable<SaleOrderItem>> GetAllAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}
