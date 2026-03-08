using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Repositories
{
    public class StockDocumentRepository : IStockDocumentRepository
    {
        private readonly InventoryDbContext _context;

        public StockDocumentRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<StockDocument>> GetAllAsync()
        {
            return await _context.StockDocuments
                .Include(x => x.FromLocation)
                .Include(x => x.ToLocation)
                .ToListAsync();
        }

        public async Task<IEnumerable<StockDocument>> GetDeliveriesAsync(string? status = null, string? documentType = null)
        {
            var query = _context.StockDocuments
                .Include(x => x.FromLocation)
                .Include(x => x.ToLocation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(x => x.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(documentType))
            {
                query = query.Where(x => x.DocumentType == documentType);
            }
            else
            {
                query = query.Where(x => x.DocumentType == "delivery" || x.DocumentType == "transfer");
            }

            return await query
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .ToListAsync();
        }

        public async Task<StockDocument?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.StockDocuments
                .Include(x => x.FromLocation)
                .Include(x => x.ToLocation)
                .Include(x => x.StockTransactions)
                    .ThenInclude(t => t.Product)
                .Include(x => x.StockTransactions)
                    .ThenInclude(t => t.Uom)
                .Include(x => x.StockTransactions)
                    .ThenInclude(t => t.FromLocation)
                .Include(x => x.StockTransactions)
                    .ThenInclude(t => t.ToLocation)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<StockDocument?> GetByIdAsync(int id)
        {
            return await _context.StockDocuments.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task AddAsync(StockDocument stockDocument)
        {
            await _context.StockDocuments.AddAsync(stockDocument);
        }

        public Task UpdateAsync(StockDocument stockDocument)
        {
            _context.StockDocuments.Update(stockDocument);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(StockDocument stockDocument)
        {
            _context.StockDocuments.Remove(stockDocument);
            return Task.CompletedTask;
        }

        public async Task<int> CountByStatusAsync(string status, string? documentType = null)
        {
            var query = _context.StockDocuments.Where(x => x.Status == status);

            if (!string.IsNullOrWhiteSpace(documentType))
            {
                query = query.Where(x => x.DocumentType == documentType);
            }
            else
            {
                query = query.Where(x => x.DocumentType == "delivery" || x.DocumentType == "transfer");
            }

            return await query.CountAsync();
        }
    }
}
