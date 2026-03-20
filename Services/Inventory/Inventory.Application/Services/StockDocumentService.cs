using BuildingBlocks.Exceptions;
using Inventory.Application.DTOs;
using Inventory.Application.IRepositories;
using Inventory.Application.IServices;
using Inventory.Domain.Common.Constants;
using Inventory.Domain.Entities;

namespace Inventory.Application.Services
{
    public class StockDocumentService : IStockDocumentService
    {
        private static readonly string Pending = StockDocumentStatus.Pending.ToString().ToLowerInvariant();
        private static readonly string Done = StockDocumentStatus.Done.ToString().ToLowerInvariant();
        private static readonly string Cancelled = StockDocumentStatus.Cancelled.ToString().ToLowerInvariant();

        private readonly IUnitOfWork _unitOfWork;

        public StockDocumentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResultDto<StockDocumentListItemDto>> GetStockDocumentsAsync(int managerId, string? status, string? documentType, int page = 1, int pageSize = 5)
        {
            if (page <= 0)
                throw new BadRequestException("page must be greater than 0.");

            if (pageSize <= 0)
                throw new BadRequestException("pageSize must be greater than 0.");

            var locationIds = await GetManagerLocationIdsAsync(managerId);
            var normalizedDocumentType = NormalizeDocumentType(documentType);
            var selectedStatuses = ParseStatuses(status);

            var docs = await _unitOfWork.StockDocument.GetByLocationIdsAsync(locationIds, status: null, documentType: normalizedDocumentType);

            if (selectedStatuses.Any())
            {
                docs = docs.Where(x => !string.IsNullOrWhiteSpace(x.Status)
                    && selectedStatuses.Contains(x.Status!.Trim().ToLowerInvariant()));
            }

            var filteredDocs = docs.ToList();
            var totalItems = filteredDocs.Count;
            var totalPages = totalItems == 0 ? 0 : (int)Math.Ceiling(totalItems / (double)pageSize);

            var items = filteredDocs
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(MapListItem)
                .ToList();

            return new PagedResultDto<StockDocumentListItemDto>
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalItems = totalItems,
                TotalPages = totalPages,
                HasNext = page < totalPages,
                HasPrevious = page > 1 && totalItems > 0
            };
        }

        public async Task<StockDocumentDetailDto> GetStockDocumentByIdAsync(int managerId, int id)
        {
            var doc = await GetDocumentWithDetailsOrThrow(id);

            // Verify manager has access to this document
            var locationIds = await GetManagerLocationIdsAsync(managerId);
            var locationIdSet = locationIds.ToHashSet();

            var hasAccess = (doc.FromLocationId.HasValue && locationIdSet.Contains(doc.FromLocationId.Value))
                         || (doc.ToLocationId.HasValue && locationIdSet.Contains(doc.ToLocationId.Value));

            if (!hasAccess)
                throw new ForbiddenException("You do not have permission to view this stock document.");

            return MapDetail(doc);
        }

        public async Task<StockDocumentStatusCountDto> GetStatusCountAsync(int managerId, string? documentType)
        {
            var locationIds = await GetManagerLocationIdsAsync(managerId);
            var normalizedDocumentType = NormalizeDocumentType(documentType);

            return new StockDocumentStatusCountDto
            {
                Pending = await _unitOfWork.StockDocument.CountByStatusAndLocationIdsAsync(Pending, locationIds, normalizedDocumentType),
                Done = await _unitOfWork.StockDocument.CountByStatusAndLocationIdsAsync(Done, locationIds, normalizedDocumentType),
                Cancelled = await _unitOfWork.StockDocument.CountByStatusAndLocationIdsAsync(Cancelled, locationIds, normalizedDocumentType)
            };
        }

        // ===== PRIVATE HELPERS =====

        private async Task<List<int>> GetManagerLocationIdsAsync(int managerId)
        {
            if (managerId <= 0)
                throw new BadRequestException("ManagerId is required from context.");

            var warehouses = (await _unitOfWork.Warehouse.GetByManagerIdAsync(managerId)).ToList();
            if (!warehouses.Any())
                throw new BadRequestException("No warehouses found for this manager.");

            var warehouseIds = warehouses.Select(w => w.Id).ToHashSet();

            var allLocations = await _unitOfWork.Location.GetAllAsync();
            return allLocations
                .Where(l => l.WarehouseId.HasValue && warehouseIds.Contains(l.WarehouseId.Value))
                .Select(l => l.Id)
                .ToList();
        }

        private static HashSet<string> ParseStatuses(string? status)
        {
            var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                Pending,
                Done,
                Cancelled
            };

            if (string.IsNullOrWhiteSpace(status))
                return new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            return status
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(s => s.Trim().ToLowerInvariant())
                .Where(allowed.Contains)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        }

        private static string? NormalizeDocumentType(string? documentType)
        {
            if (string.IsNullOrWhiteSpace(documentType))
                return null;

            var normalized = documentType.Trim();
            if (normalized != StockDocumentType.SaleOrder.ToString() && normalized != StockDocumentType.TransferOrder.ToString())
                throw new BadRequestException($"documentType must be '{StockDocumentType.SaleOrder}' or '{StockDocumentType.TransferOrder}'.");

            return normalized;
        }

        private async Task<StockDocument> GetDocumentWithDetailsOrThrow(int id)
        {
            if (id <= 0) throw new BadRequestException("Id is invalid.");
            var doc = await _unitOfWork.StockDocument.GetByIdWithDetailsAsync(id);
            if (doc == null) throw new NotFoundException("Stock document not found.");
            return doc;
        }

        private static StockDocumentListItemDto MapListItem(StockDocument d)
        {
            return new StockDocumentListItemDto
            {
                Id = d.Id,
                DocumentNo = d.DocumentNo,
                DocumentType = d.DocumentType,
                Status = d.Status,
                Origin = d.Origin,
                FromLocationId = d.FromLocationId,
                FromLocationName = d.FromLocation?.Name,
                ToLocationId = d.ToLocationId,
                ToLocationName = d.ToLocation?.Name,
                CreatedAt = d.CreatedAt,
                CompletedAt = d.CompletedAt
            };
        }

        private static StockDocumentDetailDto MapDetail(StockDocument d)
        {
            return new StockDocumentDetailDto
            {
                Id = d.Id,
                DocumentNo = d.DocumentNo,
                DocumentType = d.DocumentType,
                ReferenceType = d.ReferenceType,
                ReferenceId = d.ReferenceId,
                Origin = d.Origin,
                FromLocationId = d.FromLocationId,
                FromLocationName = d.FromLocation?.Name,
                ToLocationId = d.ToLocationId,
                ToLocationName = d.ToLocation?.Name,
                Status = d.Status,
                CreatedAt = d.CreatedAt,
                CompletedAt = d.CompletedAt,
                Items = d.StockTransactions
                    .OrderBy(x => x.Id)
                    .Select(i => new StockDocumentItemDto
                    {
                        Id = i.Id,
                        ProductId = i.ProductId,
                        ProductName = i.Product?.Name,
                        UomId = i.UomId,
                        UomName = i.Uom?.Name,
                        FromLocationId = i.FromLocationId,
                        FromLocationName = i.FromLocation?.Name,
                        ToLocationId = i.ToLocationId,
                        ToLocationName = i.ToLocation?.Name,
                        LotId = i.LotId,
                        PlannedQty = i.PlannedQty,
                        ReservedQty = i.ReservedQty,
                        ActualQty = i.ActualQty,
                        Status = i.Status,
                        PlannedDate = i.PlannedDate
                    })
                    .ToList()
            };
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
        public async Task<List<StockDocument>> GetStockDocumentsByTypeAsync(string type, int? managerId, int userId)
        {
            if (string.IsNullOrWhiteSpace(type))
                throw new ArgumentException("DocumentType không được để trống");

            var effectiveManagerId = managerId.HasValue && managerId.Value > 0
                ? managerId.Value
                : userId;

            var warehouse = await _unitOfWork.Warehouse.GetWarehouseByManagerIdAsync(effectiveManagerId);
            if (warehouse == null)
                throw new UnauthorizedAccessException("Không tìm thấy warehouse cho manager/user này");

            var locations = await _unitOfWork.Location.GetLocationByWarehouseIdAsync(warehouse.Id);
            if (locations == null || !locations.Any())
                throw new UnauthorizedAccessException("Manager/User không có quyền ở bất kỳ location nào");

            var documents = await _unitOfWork.StockDocument.GetStockDocumentByDocumentTypeAsync(type);

            var filteredDocs = documents
                .Where(d => locations.Any(l => l.Id == d.ToLocationId || l.Id == d.FromLocationId))
                .ToList();

            if (!filteredDocs.Any())
                throw new KeyNotFoundException($"Không tìm thấy chứng từ loại {type} trong warehouse/location của manager/user {effectiveManagerId}");

            return filteredDocs;
        }
        public async Task<List<StockDocument>> GetPurchaseOrderDocumentsByStatusAsync(string status, int? managerId, int userId)
        {
            if (string.IsNullOrWhiteSpace(status))
                throw new ArgumentException("Status không được để trống");

            var effectiveManagerId = managerId.HasValue && managerId.Value > 0
                ? managerId.Value
                : userId;

 
            var warehouse = await _unitOfWork.Warehouse.GetWarehouseByManagerIdAsync(effectiveManagerId);
            if (warehouse == null)
                throw new UnauthorizedAccessException("Không tìm thấy warehouse cho manager/user này");

            var locations = await _unitOfWork.Location.GetLocationByWarehouseIdAsync(warehouse.Id);
            if (locations == null || !locations.Any())
                throw new UnauthorizedAccessException("Manager/User không có quyền ở bất kỳ location nào");


            var documents = await _unitOfWork.StockDocument.GetStockDocumentByDocumentTypeAsync(StockDocumentType.PurchaseOrder.ToString());


            var filteredDocs = documents
                .Where(d => d.Status.Equals(status.Trim(), StringComparison.OrdinalIgnoreCase)
                         && locations.Any(l => l.Id == d.ToLocationId || l.Id == d.FromLocationId))
                .ToList();

            if (!filteredDocs.Any())
                throw new KeyNotFoundException($"Không tìm thấy chứng từ PurchaseOrder với status {status} trong warehouse/location của manager/user {effectiveManagerId}");

            return filteredDocs;
        }
        public async Task<StockDocument> GetStockDocumentByReferenceId(int adjustmentId)
        {
            if (adjustmentId <= 0)
                throw new ArgumentException("AdjustmentId không hợp lệ");

            var stockDoc = await _unitOfWork.StockDocument.GetStockDocumentByReferenceId(adjustmentId);
            if (stockDoc == null)
                throw new KeyNotFoundException($"Không tìm thấy StockDocument cho Adjustment {adjustmentId}");

            return stockDoc;
        }

    }
}
