using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories
{
    public interface IStockTransactionRepository
    {
        Task<IEnumerable<StockTransaction>> GetAllAsync();
        Task<StockTransaction> CreateStockTransaction(StockTransaction stock);
        Task CompleteStockTransaction(int id, decimal count);
        Task<StockTransaction?> GetTransactionById(int id);
        Task<StockTransaction> CreateStockTransactionPurchase(StockTransaction transaction);
        Task<List<StockTransaction>> GetByDocumentId(int documentId);
       Task UpdateStockTransaction(StockTransaction transaction);
       

    }
}
