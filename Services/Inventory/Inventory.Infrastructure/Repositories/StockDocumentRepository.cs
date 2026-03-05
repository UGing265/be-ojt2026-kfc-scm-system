using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Inventory.Infrastructure.Repositories
{
    public class StockDocumentRepository : IStockDocumentRepository
    {
        private readonly InventoryDbContext _context;

        public StockDocumentRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public Task<IEnumerable<StockDocument>> GetAllAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}
