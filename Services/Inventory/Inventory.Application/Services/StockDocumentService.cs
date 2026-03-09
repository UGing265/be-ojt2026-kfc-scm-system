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

    }
}
