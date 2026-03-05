using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Inventory.Infrastructure.Repositories
{
    public class TransferOrderItemRepository : ITransferOrderItemRepository
    {
        private readonly InventoryDbContext _context;

        public TransferOrderItemRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public Task<IEnumerable<TransferOrderItem>> GetAllAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}
