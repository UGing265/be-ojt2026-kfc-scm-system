using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Repositories
{
    public class StockTransactionRepository : IStockTransactionRepository
    {
        private readonly InventoryDbContext _context;

        public StockTransactionRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<StockTransaction>> GetAllAsync()
        {
            return await _context.StockTransactions.ToListAsync();
        }

        public async Task<IEnumerable<StockTransaction>> GetByDocumentIdAsync(int documentId)
        {
            return await _context.StockTransactions
                .Include(x => x.Product)
                .Include(x => x.Uom)
                .Include(x => x.FromLocation)
                .Include(x => x.ToLocation)
                .Include(x => x.Lot)
                .Where(x => x.DocumentId == documentId)
                .OrderBy(x => x.Id)
                .ToListAsync();
        }

        public async Task<StockTransaction?> GetByIdAsync(int id)
        {
            return await _context.StockTransactions.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task AddAsync(StockTransaction transaction)
        {
            await _context.StockTransactions.AddAsync(transaction);
        }

        public Task UpdateAsync(StockTransaction transaction)
        {
            _context.StockTransactions.Update(transaction);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(StockTransaction transaction)
        {
            _context.StockTransactions.Remove(transaction);
            return Task.CompletedTask;
        }
    }
}
