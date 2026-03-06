using Inventory.Application.DTOs;
using Inventory.Application.IRepositories;
using Inventory.Application.IServices;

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
    }
}
