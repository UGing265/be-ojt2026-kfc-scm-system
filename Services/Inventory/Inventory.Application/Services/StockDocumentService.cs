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

        public async Task<PagedResultDto<StockDocumentListItemDto>> GetStockDocumentsAsync(string? status, string? documentType, int page = 1, int pageSize = 5)
        {
            if (page <= 0)
                throw new BadRequestException("page must be greater than 0.");

            if (pageSize <= 0)
                throw new BadRequestException("pageSize must be greater than 0.");

            var selectedStatuses = ParseStatuses(status);
            var normalizedDocumentType = NormalizeDocumentType(documentType);

            var docs = await _unitOfWork.StockDocument.GetDeliveriesAsync(status: null, documentType: normalizedDocumentType);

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

        public async Task<StockDocumentDetailDto> GetStockDocumentByIdAsync(int id)
        {
            var doc = await GetDocumentWithDetailsOrThrow(id);
            return MapDetail(doc);
        }

        public async Task<StockDocumentStatusCountDto> GetStatusCountAsync(string? documentType)
        {
            return new StockDocumentStatusCountDto
            {
                Pending = await _unitOfWork.StockDocument.CountByStatusAsync(Pending, documentType),
                Done = await _unitOfWork.StockDocument.CountByStatusAsync(Done, documentType),
                Cancelled = await _unitOfWork.StockDocument.CountByStatusAsync(Cancelled, documentType)
            };
        }

        public async Task<StockDocumentDetailDto> UpdateLocationAsync(int id, UpdateStockDocumentLocationDto dto)
        {
            var doc = await GetDocumentWithDetailsOrThrow(id);

            // Chỉ cho sửa kho khi đang pending
            if (doc.Status != null && !doc.Status.Equals(Pending, StringComparison.OrdinalIgnoreCase))
                throw new BadRequestException("Only pending stock documents can be updated.");

            doc.FromLocationId = dto.FromLocationId;
            doc.ToLocationId = dto.ToLocationId;

            foreach (var t in doc.StockTransactions)
            {
                t.FromLocationId = dto.FromLocationId;
                t.ToLocationId = dto.ToLocationId;
                await _unitOfWork.StockTransaction.UpdateAsync(t);
            }

            await _unitOfWork.StockDocument.UpdateAsync(doc);
            await _unitOfWork.SaveChangesAsync();

            var updatedDoc = await GetDocumentWithDetailsOrThrow(id);
            return MapDetail(updatedDoc);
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

            var normalized = documentType.Trim().ToLowerInvariant();
            if (normalized != "delivery" && normalized != "transfer")
                throw new BadRequestException("documentType must be 'delivery' or 'transfer'.");

            return normalized;
        }

        private async Task<StockDocument> GetDocumentWithDetailsOrThrow(int id)
        {
            if (id <= 0) throw new BadRequestException("Id is invalid.");
            var doc = await _unitOfWork.StockDocument.GetByIdWithDetailsAsync(id);
            if (doc == null) throw new NotFoundException("Delivery order not found.");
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
    }
}
