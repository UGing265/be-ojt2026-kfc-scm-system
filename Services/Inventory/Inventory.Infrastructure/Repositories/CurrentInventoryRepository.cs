using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace Inventory.Infrastructure.Repositories
{
    public class CurrentInventoryRepository : ICurrentInventoryRepository
    {
        private readonly InventoryDbContext _context;

        public CurrentInventoryRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CurrentInventory>> GetAllAsync()
        {
           return await _context.CurrentInventories.ToListAsync();
        }

        public async Task<CurrentInventory?> GetCurrentInventoryById(int id)
        {
            return await _context.CurrentInventories.FindAsync(id);
        }

        public async Task UpdateQuantityCurrentInventory(int id, decimal quantity)
        {
            var currentInventory = await GetCurrentInventoryById(id);
            if (currentInventory != null)
            {
                currentInventory.Quantity = quantity;
                _context.CurrentInventories.Update(currentInventory);
            }
        }

        public async Task<IEnumerable<CurrentInventory>> GetByLocationAsync(int locationId)
        {
          

            return await _context.CurrentInventories
                                 .Where(ci => ci.LocationId == locationId)
                                 .ToListAsync();
        }


    }
}
