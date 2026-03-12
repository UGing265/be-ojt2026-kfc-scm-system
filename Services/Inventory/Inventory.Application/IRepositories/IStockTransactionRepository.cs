using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories;

public interface IStockTransactionRepository
{
    Task<IEnumerable<StockTransaction>> GetAllAsync();
    Task<IEnumerable<StockTransaction>> GetByDocumentIdAsync(int documentId);
    Task<StockTransaction?> GetByIdAsync(int id);
    Task AddAsync(StockTransaction transaction);
    Task UpdateAsync(StockTransaction transaction);
    Task DeleteAsync(StockTransaction transaction);
}
