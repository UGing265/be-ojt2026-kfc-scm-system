using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories;

public interface IStockDocumentRepository
{
    Task<IEnumerable<StockDocument>> GetAllAsync();
    Task<IEnumerable<StockDocument>> GetDeliveriesAsync(string? status = null, string? documentType = null);
    Task<StockDocument?> GetByIdWithDetailsAsync(int id);
    Task<StockDocument?> GetByIdAsync(int id);
    Task AddAsync(StockDocument stockDocument);
    Task UpdateAsync(StockDocument stockDocument);
    Task DeleteAsync(StockDocument stockDocument);
    Task<int> CountByStatusAsync(string status, string? documentType = null);
    Task<IEnumerable<StockDocument>> GetByLocationIdsAsync(IEnumerable<int> locationIds, string? status = null, string? documentType = null);
    Task<int> CountByStatusAndLocationIdsAsync(string status, IEnumerable<int> locationIds, string? documentType = null);
}
