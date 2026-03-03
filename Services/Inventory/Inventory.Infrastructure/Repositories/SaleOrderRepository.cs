using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Inventory.Infrastructure.Repositories
{
    public class SaleOrderRepository : ISaleOrderRepository
    {
        private readonly InventoryDbContext _context;

        public SaleOrderRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public Task<IEnumerable<SaleOrder>> GetAllAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}
