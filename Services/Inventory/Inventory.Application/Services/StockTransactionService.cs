using Inventory.Application.DTOs;
using Inventory.Application.IRepositories;
using Inventory.Application.IServices;
using Inventory.Domain.Entities;

namespace Inventory.Application.Services
{
    public class StockTransactionService : IStockTransactionService
    {
        private readonly IUnitOfWork _unitOfWork;

        public StockTransactionService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<StockTransactionDto>> GetAllAsync()
        {
            var transactions = await _unitOfWork.StockTransaction.GetAllAsync();
            return transactions.Select(t => new StockTransactionDto
            {
                Id = t.Id,
                DocumentId = t.DocumentId,
                ProductId = t.ProductId,
                UomId = t.UomId,
                FromLocationId = t.FromLocationId,
                ToLocationId = t.ToLocationId,
                PlannedQty = t.PlannedQty,
                ActualQty = t.ActualQty,
                ReservedQty = t.ReservedQty,
                LotId = t.LotId,
                TransactionType = t.TransactionType,
                Status = t.Status,
                CreatedAt = t.CreatedAt,
                CompletedAt = t.CompletedAt,
                PlannedDate = t.PlannedDate
            });
        }

        public async Task<StockTransaction> CreateStockTransaction(StockTransaction tran)
        {
            if (tran == null)
                throw new ArgumentNullException(nameof(tran));

            if (tran.ProductId <= 0)
                throw new ArgumentException("ProductId must be greater than 0");

            if (tran.PlannedQty <= 0)
                throw new ArgumentException("Planned quantity must be greater than 0");

            var result = await _unitOfWork.StockTransaction.CreateStockTransaction(tran);
            await _unitOfWork.SaveChangesAsync();
            return result;
        }

        public async Task CompleteStockTransaction(int id, decimal actualQty)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid transaction id");

            if (actualQty < 0)
                throw new ArgumentException("Actual quantity cannot be negative");

            await _unitOfWork.StockTransaction.CompleteStockTransaction(id, actualQty);
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task<StockTransaction> GetTransactionById(int id)
        {
            var transaction = await _unitOfWork.StockTransaction.GetTransactionById(id);
            if (transaction == null)
                throw new KeyNotFoundException($"Transaction {id} not found");

            return transaction;
        }
        public async Task<StockTransaction> CreateStockTransactionPurchase(StockTransaction transaction)
        {
            if (transaction == null) throw new ArgumentNullException(nameof(transaction));
            if (transaction.ProductId == null || transaction.ProductId <= 0) throw new ArgumentException("Invalid ProductId");
            if (transaction.DocumentId <= 0) throw new ArgumentException("Invalid DocumentId");

            await _unitOfWork.StockTransaction.CreateStockTransactionPurchase(transaction);
            await _unitOfWork.SaveChangesAsync();
            return transaction;
        }
        public async Task<List<StockTransaction>> GetByDocumentId(int documentId)
        {
            return await _unitOfWork.StockTransaction.GetByDocumentId(documentId);
        }

        public async Task UpdateStockTransaction(StockTransaction transaction)
        {
            await _unitOfWork.StockTransaction.UpdateStockTransaction(transaction);
            await _unitOfWork.SaveChangesAsync();
        }

    }
}
