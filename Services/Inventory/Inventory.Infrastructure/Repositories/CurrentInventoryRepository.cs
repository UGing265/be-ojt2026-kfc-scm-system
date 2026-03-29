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
                                 .Include(ci => ci.Product)
                                 .Where(ci => ci.LocationId == locationId)
                                 .ToListAsync();
        }

        public async Task<CurrentInventory?> GetCurrentInventoryByLotIdAndProductIdAndLocationId(int productId, int lotId, int location)
        {
            return await _context.CurrentInventories
                .FirstOrDefaultAsync(ci => ci.ProductId == productId && ci.LotId == lotId && ci.LocationId == location);
        }

        public async Task<CurrentInventory> CreateCurrentInventory(CurrentInventory currentInventory)
        {
            await _context.CurrentInventories.AddAsync(currentInventory);
            return currentInventory;
        }

        public async Task UpdateCurrentInventory(CurrentInventory inventory)
        {
            _context.CurrentInventories.Update(inventory);
            await Task.CompletedTask;
        }
        public async Task<IEnumerable<CurrentInventory>> GetByIdsAsync(List<int> ids)
        {
            return await _context.CurrentInventories
                .Include(ci => ci.Product)
                .ThenInclude(p => p.Category)
                .Where(ci => ids.Contains(ci.Id))
                .ToListAsync();
        }
        public async Task<List<CurrentInventory>> GetCurrentInventoriesByLocationIdsAsync(List<int> locationIds)
        {
            if (locationIds == null || !locationIds.Any())
                throw new ArgumentException("Danh sách locationId không được rỗng");

            var inventories = await _context.CurrentInventories
                .Where(inv => inv.LocationId.HasValue && locationIds.Contains(inv.LocationId.Value))
                .ToListAsync();

            return inventories;
        }

        public async Task<List<CurrentInventory>> GetCurrentInventoriesByLotIdAsync(int lotId)
        {
            return await _context.CurrentInventories
                .Include(ci => ci.Location)
                .Where(ci => ci.LotId == lotId)
                .ToListAsync();
        }

        public async Task<List<CurrentInventory>> GetCurrentInventoriesByLotIdsAsync(List<int> lotIds)
        {
            if (lotIds == null || !lotIds.Any())
                return new List<CurrentInventory>();

            return await _context.CurrentInventories
                .Include(ci => ci.Location)
                .Where(ci => ci.LotId.HasValue && lotIds.Contains(ci.LotId.Value))
                .ToListAsync();
        }

        public async Task<List<string>> GetDistinctProductTypesAsync()
        {
            return await _context.Products
                 .Where(p => p.IsActive == true && !string.IsNullOrWhiteSpace(p.ProductType))
                 .Select(p => p.ProductType!)
                 .Distinct()
                 .ToListAsync();
        }

        public async Task<List<string>> GetDistinctCategoriesAsync()
        {
            return await _context.Products
                 .Where(p => p.IsActive == true && p.Category != null && !string.IsNullOrWhiteSpace(p.Category.Name))
                 .Select(p => p.Category!.Name!)
                 .Distinct()
                 .ToListAsync();
        }
    }
}
