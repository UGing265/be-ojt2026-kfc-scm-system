using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Inventory.Infrastructure.Repositories
{
    public class LocationRepository : ILocationRepository
    {
        private readonly InventoryDbContext _context;

        public LocationRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public Task<IEnumerable<Location>> GetAllAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}
