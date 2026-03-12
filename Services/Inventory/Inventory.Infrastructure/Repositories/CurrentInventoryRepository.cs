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

        public async Task<CurrentInventory?> GetByProductLocationLotAsync(int productId, int locationId, int? lotId)
        {
            return await _context.CurrentInventories.FirstOrDefaultAsync(x =>
                x.ProductId == productId
                && x.LocationId == locationId
                && x.LotId == lotId);
        }

        public async Task<List<CurrentInventory>> GetAvailableByProductLocationAsync(int productId, int locationId)
        {
            return await _context.CurrentInventories
                .Include(x => x.Lot)
                .Where(x => x.ProductId == productId
                    && x.LocationId == locationId
                    && x.LotId.HasValue
                    && ((x.Quantity ?? 0) - (x.ReservedQuantity ?? 0)) > 0)
                .ToListAsync();
        }

        public async Task<List<CurrentInventory>> GetAllByProductLocationAsync(int productId, int locationId)
        {
            return await _context.CurrentInventories
                .Include(x => x.Lot)
                .Where(x => x.ProductId == productId
                    && x.LocationId == locationId
                    && x.LotId.HasValue)
                .ToListAsync();
        }

        public async Task<List<CurrentInventory>> GetReservedByProductLocationAsync(int productId, int locationId)
        {
            return await _context.CurrentInventories
                .Include(x => x.Lot)
                .Where(x => x.ProductId == productId
                    && x.LocationId == locationId
                    && x.LotId.HasValue
                    && (x.ReservedQuantity ?? 0) > 0)
                .ToListAsync();
        }

        public async Task AddAsync(CurrentInventory currentInventory)
        {
            await _context.CurrentInventories.AddAsync(currentInventory);
        }

        public Task UpdateAsync(CurrentInventory currentInventory)
        {
            _context.CurrentInventories.Update(currentInventory);
            return Task.CompletedTask;
        }
    }
}
