using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Inventory.Infrastructure.Repositories
{
    public class ProductLotRepository : IProductLotRepository
    {
        private readonly InventoryDbContext _context;

        public ProductLotRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public Task<IEnumerable<ProductLot>> GetAllAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}
