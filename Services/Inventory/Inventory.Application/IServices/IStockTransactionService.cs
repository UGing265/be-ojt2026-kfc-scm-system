using Inventory.Application.DTOs;

namespace Inventory.Application.IServices
{
    public interface IStockTransactionService
    {
        Task<IEnumerable<StockTransactionDto>> GetAllAsync();
    }
}
