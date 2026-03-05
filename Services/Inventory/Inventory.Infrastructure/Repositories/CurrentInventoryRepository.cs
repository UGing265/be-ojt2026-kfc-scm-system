using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Inventory.Infrastructure.Repositories
{
    public class CurrentInventoryRepository : ICurrentInventoryRepository
    {
        private readonly InventoryDbContext _context;

        public CurrentInventoryRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public Task<IEnumerable<CurrentInventory>> GetAllAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}
