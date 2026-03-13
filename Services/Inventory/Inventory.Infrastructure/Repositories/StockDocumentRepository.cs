using Inventory.Application.DTOs;
using Inventory.Application.IRepositories;
using Inventory.Domain.Common.Constants;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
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

        public async Task<List<StockDocument>> GetAllAsync()
        {
            return await _context.StockDocuments.ToListAsync();
        }

        public async Task<StockDocument> CreateStockDocument(CreateStockDocumentDto dto)
        {
            var year = DateTime.UtcNow.Year;
            var count = await _context.StockDocuments
                                      .CountAsync(x => x.CreatedAt.HasValue && x.CreatedAt.Value.Year == year);

            var stockDocument = new StockDocument
            {
                DocumentNo = $"ADJ-{year}-{count + 1:D3}",
                DocumentType = StockDocumentType.Adjustment.ToString(),
                ReferenceType = StockDocumentReferenceType.InventoryAdjustment.ToString(),
                ReferenceId = dto.ReferenceId,
                FromLocationId = dto.FromLocationId,
                ToLocationId = dto.ToLocationId,
                Status = StockDocumentStatus.Pending.ToString(),
                CreatedAt = DateTime.UtcNow,
            };

            await _context.StockDocuments.AddAsync(stockDocument);
            return stockDocument;
        }

        public async Task CompletedStockDocumentStatus(int id, string origin)
        {
            var stockDocument = await _context.StockDocuments.FindAsync(id);
            if (stockDocument != null)
            {
                stockDocument.Status = StockDocumentStatus.Completed.ToString();
                stockDocument.Origin = origin;
                stockDocument.CompletedAt = DateTime.UtcNow;

                _context.StockDocuments.Update(stockDocument);
            }
        }

        public async Task<StockDocument?> GetStockDocumentById(int id)
        {
            return await _context.StockDocuments.FindAsync(id);
        }

        public async Task<StockDocument?> GetStockDocumentByPoNo(string poNo)
        {
            return await _context.StockDocuments.FirstOrDefaultAsync(x => x.DocumentNo == poNo);

        }

        public async Task<StockDocument> CreateStockDocumentPurchase(StockDocument stockDocument)
        {
            await _context.StockDocuments.AddAsync(stockDocument);
            return stockDocument;
        }
        public async Task UpdateStockDocument(StockDocument doc)
        {
            _context.StockDocuments.Update(doc);
            await Task.CompletedTask;
        }

    }
}
