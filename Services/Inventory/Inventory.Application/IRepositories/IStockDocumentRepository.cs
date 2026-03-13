using Inventory.Application.DTOs;
using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories
{
    public interface IStockDocumentRepository
    {
        Task<List<StockDocument>> GetAllAsync();
        Task<StockDocument> CreateStockDocument(CreateStockDocumentDto dto);
        Task CompletedStockDocumentStatus(int id, string origin);
        Task<StockDocument?> GetStockDocumentById(int id);

        Task<StockDocument?> GetStockDocumentByPoNo(string poNo);

        Task<StockDocument> CreateStockDocumentPurchase(StockDocument stockDocument);
        Task UpdateStockDocument(StockDocument doc);


    }
}
