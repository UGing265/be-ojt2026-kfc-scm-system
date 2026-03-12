using Inventory.Application.DTOs;
using Inventory.Domain.Entities;

namespace Inventory.Application.IServices
{
    public interface IStockDocumentService
    {
        Task<StockDocument> CreateStockDocument(CreateStockDocumentDto dto);
        Task CompleteStockDocument(int id, string origin);
        Task<StockDocument> GetStockDocumentById(int id);
        Task<StockDocument?> GetStockDocumentByPoNo(string poNo);
        Task<StockDocument> CreateStockDocumentPurchase(StockDocument stockDocument);
        Task<List<StockDocument>> GetAllAsync();
        Task UpdateStockDocument(StockDocument doc);
    }
}
