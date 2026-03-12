using BuildingBlocks.Exceptions;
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

        public async Task<IEnumerable<StockTransactionDto>> GetByDocumentIdAsync(int managerId, int documentId)
        {
            if (managerId <= 0)
                throw new BadRequestException("ManagerId is required from context.");

            if (documentId <= 0)
                throw new BadRequestException("DocumentId is invalid.");

            // Verify the document exists
            var doc = await _unitOfWork.StockDocument.GetByIdAsync(documentId);
            if (doc == null)
                throw new NotFoundException("Stock document not found.");

            // Verify manager has access to this document's locations
            var warehouses = (await _unitOfWork.Warehouse.GetByManagerIdAsync(managerId)).ToList();
            if (!warehouses.Any())
                throw new BadRequestException("No warehouses found for this manager.");

            var warehouseIds = warehouses.Select(w => w.Id).ToHashSet();
            var allLocations = await _unitOfWork.Location.GetAllAsync();
            var managerLocationIds = allLocations
                .Where(l => l.WarehouseId.HasValue && warehouseIds.Contains(l.WarehouseId.Value))
                .Select(l => l.Id)
                .ToHashSet();

            var hasAccess = (doc.FromLocationId.HasValue && managerLocationIds.Contains(doc.FromLocationId.Value))
                         || (doc.ToLocationId.HasValue && managerLocationIds.Contains(doc.ToLocationId.Value));

            if (!hasAccess)
                throw new ForbiddenException("You do not have permission to view transactions of this stock document.");

            var transactions = await _unitOfWork.StockTransaction.GetByDocumentIdAsync(documentId);
            return transactions.Select(t => new StockTransactionDto
            {
                Id = t.Id,
                DocumentId = t.DocumentId,
                ProductId = t.ProductId,
                ProductName = t.Product?.Name,
                UomId = t.UomId,
                UomName = t.Uom?.Name,
                FromLocationId = t.FromLocationId,
                FromLocationName = t.FromLocation?.Name,
                ToLocationId = t.ToLocationId,
                ToLocationName = t.ToLocation?.Name,
                PlannedQty = t.PlannedQty,
                ActualQty = t.ActualQty,
                ReservedQty = t.ReservedQty,
                LotId = t.LotId,
                LotName = t.Lot?.LotNumber,
                TransactionType = t.TransactionType,
                Status = t.Status,
                CreatedAt = t.CreatedAt,
                CompletedAt = t.CompletedAt,
                PlannedDate = t.PlannedDate
            });
        }
    }
}
