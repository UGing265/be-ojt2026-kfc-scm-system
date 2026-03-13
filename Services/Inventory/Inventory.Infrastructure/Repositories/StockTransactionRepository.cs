using Inventory.Application.DTOs;
using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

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
        public async Task<StockTransaction> CreateStockTransaction(StockTransaction stock)
        {
            var stockTransaction = new StockTransaction
            {
                DocumentId = stock.DocumentId,
                ProductId = stock.ProductId,
                UomId = stock.UomId,
                FromLocationId = stock.FromLocationId,
                ToLocationId = stock.ToLocationId,
                PlannedQty = stock.PlannedQty,
                ReservedQty = stock.ReservedQty,
                LotId = stock.LotId,
                TransactionType = StockTransactionType.Adjustment.ToString(),
                Status = StockTransactionStatus.Pending.ToString(),
                CreatedAt = DateTime.UtcNow,
            };

            await _context.StockTransactions.AddAsync(stockTransaction);
            await _context.SaveChangesAsync();
            return stockTransaction;
        }

        public async Task CompleteStockTransaction(int id, decimal count)
        {
            var stockTransaction = await _context.StockTransactions.FindAsync(id);
            if (stockTransaction != null)
            {
                stockTransaction.Status = StockTransactionStatus.Completed.ToString();
                stockTransaction.CompletedAt = DateTime.UtcNow;
                stockTransaction.ActualQty = count;

                _context.StockTransactions.Update(stockTransaction);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<StockTransaction?> GetTransactionById(int id)
        {
            return await _context.StockTransactions.FindAsync(id);
        }

        public async Task<StockTransaction> CreateStockTransactionPurchase(StockTransaction transaction)
        {
            await _context.StockTransactions.AddAsync(transaction);
            return transaction;
        }
        public async Task<List<StockTransaction>> GetByDocumentId(int documentId)
        {
            return await _context.StockTransactions
                .Where(x => x.DocumentId == documentId)
                .ToListAsync();
        }

        public async Task UpdateStockTransaction(StockTransaction transaction)
        {
            _context.StockTransactions.Update(transaction);
            await Task.CompletedTask;
        }
    }
}
