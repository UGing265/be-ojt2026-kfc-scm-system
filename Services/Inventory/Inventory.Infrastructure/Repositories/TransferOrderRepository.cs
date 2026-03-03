using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Inventory.Infrastructure.Repositories
{
    public class TransferOrderRepository : ITransferOrderRepository
    {
        private readonly InventoryDbContext _context;

        public TransferOrderRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public Task<IEnumerable<TransferOrder>> GetAllAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}
