using Inventory.Application.DTOs;
using Inventory.Application.IRepositories;
using Inventory.Application.IServices;
using Inventory.Domain.Entities;

namespace Inventory.Application.Services
{
    public class StockDocumentService : IStockDocumentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public StockDocumentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<StockDocument> CreateStockDocument(CreateStockDocumentDto dto)
        {
            if (dto.ReferenceId <= 0)
                throw new ArgumentException("ReferenceId must be greater than 0");

            if (dto.FromLocationId <= 0)
                throw new ArgumentException("LocationId must be greater than 0");

            var doc = await _unitOfWork.StockDocument.CreateStockDocument(dto);
            await _unitOfWork.SaveChangesAsync();
            return doc;
        }

        public async Task CompleteStockDocument(int id, string origin)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid document id");

            await _unitOfWork.StockDocument.CompletedStockDocumentStatus(id, origin);
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task<StockDocument> GetStockDocumentById(int id)
        {
            var doc = await _unitOfWork.StockDocument.GetStockDocumentById(id);
            if (doc == null)
                throw new KeyNotFoundException($"StockDocument {id} not found");

            return doc;
        }
        public async Task<StockDocument?> GetStockDocumentByPoNo(string poNo)
        {
            if (string.IsNullOrWhiteSpace(poNo)) throw new ArgumentException("PoNo cannot be empty");
            return await _unitOfWork.StockDocument.GetStockDocumentByPoNo(poNo);
        }

        public async Task<StockDocument> CreateStockDocumentPurchase(StockDocument stockDocument)
        {
            if (stockDocument == null) throw new ArgumentNullException(nameof(stockDocument));
            if (string.IsNullOrWhiteSpace(stockDocument.DocumentNo)) throw new ArgumentException("DocumentNo cannot be empty");

            await _unitOfWork.StockDocument.CreateStockDocumentPurchase(stockDocument);
            await _unitOfWork.SaveChangesAsync();
            return stockDocument;
        }
        public async Task<List<StockDocument>> GetAllAsync()
        {
            return await _unitOfWork.StockDocument.GetAllAsync();
        }
        public async Task UpdateStockDocument(StockDocument doc)
        {
            if (doc == null) throw new ArgumentNullException(nameof(doc));

            await _unitOfWork.StockDocument.UpdateStockDocument(doc);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
