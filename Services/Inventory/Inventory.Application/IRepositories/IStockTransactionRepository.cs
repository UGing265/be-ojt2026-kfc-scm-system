using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories
{
    public interface IStockTransactionRepository
    {
        Task<IEnumerable<StockTransaction>> GetAllAsync();
        Task<StockTransaction> CreateStockTransaction(StockTransaction stock);
        Task CompleteStockTransaction(int id, decimal count);
        Task<StockTransaction?> GetTransactionById(int id);

    }
}
