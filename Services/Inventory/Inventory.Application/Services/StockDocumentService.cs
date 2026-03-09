using BuildingBlocks.Exceptions;
using Inventory.Application.DTOs;
using Inventory.Application.IRepositories;
using Inventory.Application.IServices;
using Inventory.Domain.Entities;

namespace Inventory.Application.Services
{
    public class StockDocumentService : IStockDocumentService
    {
        private const string Draft = "draft";
        private const string Waiting = "waiting";
        private const string Ready = "ready";
        private const string Done = "done";
        private const string Cancelled = "cancelled";

        private readonly IUnitOfWork _unitOfWork;

        public StockDocumentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResultDto<DeliveryOrderListItemDto>> GetDeliveryOrdersAsync(string? status, string? documentType, int page = 1, int pageSize = 5)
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

            return new PagedResultDto<DeliveryOrderListItemDto>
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

        public async Task<DeliveryOrderDetailDto> GetDeliveryOrderByIdAsync(int id)
        {
            var doc = await GetDocumentWithDetailsOrThrow(id);
            return MapDetail(doc);
        }

        public async Task<DeliveryOrderDetailDto> CreateDeliveryOrderAsync(CreateDeliveryOrderDto dto)
        {
            ValidateCreateDto(dto);
            await ValidateHeaderRefs(dto.DocumentType, dto.FromLocationId, dto.ToLocationId);

            var now = DateTime.UtcNow;
            var nextDocumentNo = await GenerateDocumentNoAsync(dto.DocumentType);

            var doc = new StockDocument
            {
                DocumentNo = nextDocumentNo,
                DocumentType = dto.DocumentType.Trim().ToLowerInvariant(),
                ReferenceType = dto.ReferenceType,
                ReferenceId = dto.ReferenceId,
                Origin = dto.Origin,
                FromLocationId = dto.FromLocationId,
                ToLocationId = dto.ToLocationId,
                Status = Draft,
                CreatedAt = now
            };

            await _unitOfWork.StockDocument.AddAsync(doc);
            await _unitOfWork.SaveChangesAsync();

            foreach (var item in dto.Items)
            {
                await ValidateItemDto(item);

                var transaction = new StockTransaction
                {
                    DocumentId = doc.Id,
                    ProductId = item.ProductId,
                    UomId = item.UomId,
                    PlannedQty = item.PlannedQty,
                    ActualQty = 0,
                    ReservedQty = 0,
                    LotId = item.LotId,
                    FromLocationId = item.FromLocationId ?? doc.FromLocationId,
                    ToLocationId = item.ToLocationId ?? doc.ToLocationId,
                    TransactionType = doc.DocumentType,
                    Status = Draft,
                    CreatedAt = now,
                    PlannedDate = dto.PlannedDate
                };

                await _unitOfWork.StockTransaction.AddAsync(transaction);
            }

            await _unitOfWork.SaveChangesAsync();
            var created = await GetDocumentWithDetailsOrThrow(doc.Id);
            return MapDetail(created);
        }

        public async Task<DeliveryOrderDetailDto> UpdateDeliveryOrderAsync(int id, UpdateDeliveryOrderDto dto)
        {
            var doc = await GetDocumentOrThrow(id);
            EnsureMutable(doc.Status);

            if (dto.FromLocationId.HasValue && dto.FromLocationId.Value > 0)
            {
                var fromLoc = await _unitOfWork.Location.GetByIdAsync(dto.FromLocationId.Value);
                if (fromLoc == null) throw new BadRequestException("From location not found.");
                doc.FromLocationId = dto.FromLocationId;
            }

            if (dto.ToLocationId.HasValue && dto.ToLocationId.Value > 0)
            {
                var toLoc = await _unitOfWork.Location.GetByIdAsync(dto.ToLocationId.Value);
                if (toLoc == null) throw new NotFoundException("To location not found.");
                doc.ToLocationId = dto.ToLocationId;
            }

            if (doc.DocumentType == "transfer")
            {
                if (!doc.FromLocationId.HasValue || !doc.ToLocationId.HasValue)
                    throw new BadRequestException("Transfer document must have from/to location.");
                if (doc.FromLocationId == doc.ToLocationId)
                    throw new BadRequestException("FromLocation and ToLocation must be different.");
            }

            doc.ReferenceType = dto.ReferenceType ?? doc.ReferenceType;
            doc.ReferenceId = dto.ReferenceId ?? doc.ReferenceId;
            doc.Origin = dto.Origin ?? doc.Origin;

            if (dto.PlannedDate.HasValue)
            {
                var detailDoc = await GetDocumentWithDetailsOrThrow(id);
                foreach (var item in detailDoc.StockTransactions)
                {
                    item.PlannedDate = dto.PlannedDate;
                    await _unitOfWork.StockTransaction.UpdateAsync(item);
                }
            }

            await _unitOfWork.StockDocument.UpdateAsync(doc);
            await _unitOfWork.SaveChangesAsync();

            var updated = await GetDocumentWithDetailsOrThrow(id);
            return MapDetail(updated);
        }

        public async Task DeleteDeliveryOrderAsync(int id)
        {
            var doc = await GetDocumentWithDetailsOrThrow(id);
            EnsureDeleteAllowed(doc.Status);

            foreach (var item in doc.StockTransactions.ToList())
            {
                await _unitOfWork.StockTransaction.DeleteAsync(item);
            }

            await _unitOfWork.StockDocument.DeleteAsync(doc);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<DeliveryOrderDetailDto> AddItemAsync(int documentId, DeliveryOrderItemUpsertDto dto)
        {
            var doc = await GetDocumentOrThrow(documentId);
            EnsureMutable(doc.Status);
            await ValidateItemDto(dto);

            var item = new StockTransaction
            {
                DocumentId = documentId,
                ProductId = dto.ProductId,
                UomId = dto.UomId,
                PlannedQty = dto.PlannedQty,
                ActualQty = 0,
                ReservedQty = 0,
                LotId = dto.LotId,
                FromLocationId = dto.FromLocationId ?? doc.FromLocationId,
                ToLocationId = dto.ToLocationId ?? doc.ToLocationId,
                TransactionType = doc.DocumentType,
                Status = doc.Status,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.StockTransaction.AddAsync(item);
            await _unitOfWork.SaveChangesAsync();

            var result = await GetDocumentWithDetailsOrThrow(documentId);
            return MapDetail(result);
        }

        public async Task<DeliveryOrderDetailDto> UpdateItemAsync(int documentId, int itemId, DeliveryOrderItemUpsertDto dto)
        {
            var doc = await GetDocumentOrThrow(documentId);
            EnsureMutable(doc.Status);
            await ValidateItemDto(dto);

            var item = await _unitOfWork.StockTransaction.GetByIdAsync(itemId);
            if (item == null || item.DocumentId != documentId)
                throw new BadRequestException("Delivery order item not found.");

            item.ProductId = dto.ProductId;
            item.UomId = dto.UomId;
            item.PlannedQty = dto.PlannedQty;
            item.LotId = dto.LotId;
            item.FromLocationId = dto.FromLocationId ?? doc.FromLocationId;
            item.ToLocationId = dto.ToLocationId ?? doc.ToLocationId;

            await _unitOfWork.StockTransaction.UpdateAsync(item);
            await _unitOfWork.SaveChangesAsync();

            var result = await GetDocumentWithDetailsOrThrow(documentId);
            return MapDetail(result);
        }

        public async Task<DeliveryOrderDetailDto> DeleteItemAsync(int documentId, int itemId)
        {
            var doc = await GetDocumentOrThrow(documentId);
            EnsureMutable(doc.Status);

            var item = await _unitOfWork.StockTransaction.GetByIdAsync(itemId);
            if (item == null || item.DocumentId != documentId)
                throw new NotFoundException("Delivery order item not found.");

            await _unitOfWork.StockTransaction.DeleteAsync(item);
            await _unitOfWork.SaveChangesAsync();

            var result = await GetDocumentWithDetailsOrThrow(documentId);
            return MapDetail(result);
        }

        public async Task<DeliveryOrderDetailDto> MarkWaitingAsync(int id)
        {
            var doc = await GetDocumentWithDetailsOrThrow(id);
            EnsureStatus(doc.Status, Draft);
            EnsureHasItems(doc);

            doc.Status = Waiting;
            foreach (var item in doc.StockTransactions)
            {
                item.Status = Waiting;
                await _unitOfWork.StockTransaction.UpdateAsync(item);
            }

            await _unitOfWork.StockDocument.UpdateAsync(doc);
            await _unitOfWork.SaveChangesAsync();

            return MapDetail(await GetDocumentWithDetailsOrThrow(id));
        }

        public async Task<DeliveryOrderDetailDto> MarkReadyAsync(int id)
        {
            var doc = await GetDocumentWithDetailsOrThrow(id);
            if (doc.Status != Draft && doc.Status != Waiting)
                throw new BadRequestException("Only draft/waiting delivery orders can be marked ready.");
            EnsureHasItems(doc);

            foreach (var item in doc.StockTransactions)
            {
                await EnsureAvailableStock(item);
            }

            doc.Status = Ready;
            foreach (var item in doc.StockTransactions)
            {
                item.Status = Ready;
                item.ReservedQty = item.PlannedQty ?? 0;
                await ReserveStock(item, item.PlannedQty ?? 0);
                await _unitOfWork.StockTransaction.UpdateAsync(item);
            }

            await _unitOfWork.StockDocument.UpdateAsync(doc);
            await _unitOfWork.SaveChangesAsync();

            return MapDetail(await GetDocumentWithDetailsOrThrow(id));
        }

        public async Task<DeliveryOrderDetailDto> ConfirmAsync(int id)
        {
            var doc = await GetDocumentWithDetailsOrThrow(id);
            EnsureStatus(doc.Status, Ready);
            EnsureHasItems(doc);

            foreach (var item in doc.StockTransactions)
            {
                var qty = item.PlannedQty ?? 0;
                if (qty <= 0) throw new NotFoundException($"Invalid planned quantity for item {item.Id}.");

                await ConsumeStock(item, qty);

                if (doc.DocumentType == "transfer")
                {
                    await IncreaseDestinationStock(item, qty);
                }

                item.ActualQty = qty;
                item.ReservedQty = 0;
                item.Status = Done;
                item.CompletedAt = DateTime.UtcNow;

                await _unitOfWork.StockTransaction.UpdateAsync(item);
            }

            doc.Status = Done;
            doc.CompletedAt = DateTime.UtcNow;

            await _unitOfWork.StockDocument.UpdateAsync(doc);
            await _unitOfWork.SaveChangesAsync();

            return MapDetail(await GetDocumentWithDetailsOrThrow(id));
        }

        public async Task<DeliveryOrderDetailDto> CancelAsync(int id)
        {
            var doc = await GetDocumentWithDetailsOrThrow(id);
            if (doc.Status == Done)
                throw new BadRequestException("Done delivery order cannot be cancelled.");
            if (doc.Status == Cancelled)
                throw new BadRequestException("Delivery order is already cancelled.");

            foreach (var item in doc.StockTransactions)
            {
                var reserved = item.ReservedQty ?? 0;
                if (reserved > 0)
                {
                    await ReleaseReservedStock(item, reserved);
                    item.ReservedQty = 0;
                }

                item.Status = Cancelled;
                await _unitOfWork.StockTransaction.UpdateAsync(item);
            }

            doc.Status = Cancelled;
            await _unitOfWork.StockDocument.UpdateAsync(doc);
            await _unitOfWork.SaveChangesAsync();

            return MapDetail(await GetDocumentWithDetailsOrThrow(id));
        }

        public async Task<DeliveryOrderStatusCountDto> GetStatusCountAsync(string? documentType)
        {
            return new DeliveryOrderStatusCountDto
            {
                Draft = await _unitOfWork.StockDocument.CountByStatusAsync(Draft, documentType),
                Waiting = await _unitOfWork.StockDocument.CountByStatusAsync(Waiting, documentType),
                Ready = await _unitOfWork.StockDocument.CountByStatusAsync(Ready, documentType),
                Done = await _unitOfWork.StockDocument.CountByStatusAsync(Done, documentType),
                Cancelled = await _unitOfWork.StockDocument.CountByStatusAsync(Cancelled, documentType)
            };
        }

        private async Task<string> GenerateDocumentNoAsync(string documentType)
        {
            var docs = await _unitOfWork.StockDocument.GetDeliveriesAsync(documentType: documentType);
            var prefix = documentType.Trim().ToLowerInvariant() == "transfer" ? "TR/" : "DO/";
            var next = docs.Count() + 1;
            return $"{prefix}{next:D5}";
        }

        private async Task ValidateHeaderRefs(string documentType, int fromLocationId, int? toLocationId)
        {
            var fromLoc = await _unitOfWork.Location.GetByIdAsync(fromLocationId);
            if (fromLoc == null) throw new NotFoundException("From location not found.");

            if (documentType == "transfer")
            {
                if (!toLocationId.HasValue)
                    throw new BadRequestException("To location is required for transfer.");

                var toLoc = await _unitOfWork.Location.GetByIdAsync(toLocationId.Value);
                if (toLoc == null) throw new NotFoundException("To location not found.");

                if (toLocationId == fromLocationId)
                    throw new BadRequestException("FromLocation and ToLocation must be different.");
            }
        }

        private async Task ValidateItemDto(DeliveryOrderItemUpsertDto dto)
        {
            if (dto.ProductId <= 0) throw new BadRequestException("ProductId is invalid.");
            if (dto.UomId <= 0) throw new BadRequestException("UomId is invalid.");
            if (dto.PlannedQty <= 0) throw new BadRequestException("PlannedQty must be greater than 0.");

            var product = await _unitOfWork.Product.GetByIdAsync(dto.ProductId);
            if (product == null) throw new NotFoundException($"Product {dto.ProductId} not found.");

            var uom = await _unitOfWork.Uom.GetByIdAsync(dto.UomId);
            if (uom == null) throw new NotFoundException($"Uom {dto.UomId} not found.");

            if (dto.FromLocationId.HasValue)
            {
                var fromLoc = await _unitOfWork.Location.GetByIdAsync(dto.FromLocationId.Value);
                if (fromLoc == null) throw new NotFoundException("Item from location not found.");
            }

            if (dto.ToLocationId.HasValue)
            {
                var toLoc = await _unitOfWork.Location.GetByIdAsync(dto.ToLocationId.Value);
                if (toLoc == null) throw new NotFoundException("Item to location not found.");
            }
        }

        private static void ValidateCreateDto(CreateDeliveryOrderDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.FromLocationId <= 0) throw new BadRequestException("FromLocationId is required.");

            dto.DocumentType = dto.DocumentType?.Trim().ToLowerInvariant() ?? "delivery";
            if (dto.DocumentType != "delivery" && dto.DocumentType != "transfer")
                throw new BadRequestException("DocumentType must be 'delivery' or 'transfer'.");
        }

        private static void EnsureMutable(string? status)
        {
            if (status == Done || status == Cancelled)
                throw new BadRequestException("Delivery order is immutable in done/cancelled status.");
        }

        private static void EnsureDeleteAllowed(string? status)
        {
            if (status != Draft && status != Waiting)
                throw new BadRequestException("Only draft/waiting delivery orders can be deleted.");
        }

        private static void EnsureStatus(string? actual, string expected)
        {
            if (actual != expected)
                throw new BadRequestException($"Invalid status transition. Expected '{expected}', actual '{actual}'.");
        }

        private static void EnsureHasItems(StockDocument doc)
        {
            if (!doc.StockTransactions.Any())
                throw new BadRequestException("Delivery order must have at least one item.");
        }

        private static HashSet<string> ParseStatuses(string? status)
        {
            var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                Draft,
                Waiting,
                Ready,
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

        private async Task EnsureAvailableStock(StockTransaction item)
        {
            if (!item.ProductId.HasValue || !item.FromLocationId.HasValue)
                throw new BadRequestException($"Item {item.Id} must have product and from location.");

            var inventory = await _unitOfWork.CurrentInventory.GetByProductLocationLotAsync(
                item.ProductId.Value,
                item.FromLocationId.Value,
                item.LotId);

            var available = (inventory?.Quantity ?? 0) - (inventory?.ReservedQuantity ?? 0);
            var required = item.PlannedQty ?? 0;

            if (available < required)
                throw new BadRequestException($"Insufficient stock for item {item.Id}. Required {required}, available {available}.");
        }

        private async Task ReserveStock(StockTransaction item, decimal qty)
        {
            if (!item.ProductId.HasValue || !item.FromLocationId.HasValue)
                throw new BadRequestException("Cannot reserve stock: missing product/location.");

            var inventory = await _unitOfWork.CurrentInventory.GetByProductLocationLotAsync(
                item.ProductId.Value,
                item.FromLocationId.Value,
                item.LotId);

            if (inventory == null) throw new NotFoundException("Inventory row not found for reserve.");

            inventory.ReservedQuantity = (inventory.ReservedQuantity ?? 0) + qty;
            await _unitOfWork.CurrentInventory.UpdateAsync(inventory);
        }

        private async Task ReleaseReservedStock(StockTransaction item, decimal qty)
        {
            if (!item.ProductId.HasValue || !item.FromLocationId.HasValue)
                return;

            var inventory = await _unitOfWork.CurrentInventory.GetByProductLocationLotAsync(
                item.ProductId.Value,
                item.FromLocationId.Value,
                item.LotId);

            if (inventory == null) return;

            var nextReserved = (inventory.ReservedQuantity ?? 0) - qty;
            inventory.ReservedQuantity = nextReserved < 0 ? 0 : nextReserved;
            await _unitOfWork.CurrentInventory.UpdateAsync(inventory);
        }

        private async Task ConsumeStock(StockTransaction item, decimal qty)
        {
            if (!item.ProductId.HasValue || !item.FromLocationId.HasValue)
                throw new BadRequestException("Cannot consume stock: missing product/location.");

            var inventory = await _unitOfWork.CurrentInventory.GetByProductLocationLotAsync(
                item.ProductId.Value,
                item.FromLocationId.Value,
                item.LotId);

            if (inventory == null)
                throw new NotFoundException($"Inventory not found for product {item.ProductId} at location {item.FromLocationId}.");

            var currentQty = inventory.Quantity ?? 0;
            if (currentQty < qty)
                throw new BadRequestException($"Insufficient stock to confirm item {item.Id}.");

            inventory.Quantity = currentQty - qty;

            var currentReserved = inventory.ReservedQuantity ?? 0;
            var releaseQty = item.ReservedQty ?? 0;
            inventory.ReservedQuantity = Math.Max(0, currentReserved - releaseQty);

            await _unitOfWork.CurrentInventory.UpdateAsync(inventory);
        }

        private async Task IncreaseDestinationStock(StockTransaction item, decimal qty)
        {
            if (!item.ProductId.HasValue || !item.ToLocationId.HasValue)
                throw new BadRequestException("Cannot increase destination stock: missing product/toLocation.");

            var destination = await _unitOfWork.CurrentInventory.GetByProductLocationLotAsync(
                item.ProductId.Value,
                item.ToLocationId.Value,
                item.LotId);

            if (destination == null)
            {
                destination = new CurrentInventory
                {
                    ProductId = item.ProductId,
                    LocationId = item.ToLocationId,
                    LotId = item.LotId,
                    Quantity = qty,
                    ReservedQuantity = 0
                };
                await _unitOfWork.CurrentInventory.AddAsync(destination);
                return;
            }

            destination.Quantity = (destination.Quantity ?? 0) + qty;
            await _unitOfWork.CurrentInventory.UpdateAsync(destination);
        }

        private async Task<StockDocument> GetDocumentOrThrow(int id)
        {
            if (id <= 0) throw new BadRequestException("Id is invalid.");
            var doc = await _unitOfWork.StockDocument.GetByIdAsync(id);
            if (doc == null) throw new NotFoundException("Delivery order not found.");
            return doc;
        }

        private async Task<StockDocument> GetDocumentWithDetailsOrThrow(int id)
        {
            if (id <= 0) throw new BadRequestException("Id is invalid.");
            var doc = await _unitOfWork.StockDocument.GetByIdWithDetailsAsync(id);
            if (doc == null) throw new NotFoundException("Delivery order not found.");
            return doc;
        }

        private static DeliveryOrderListItemDto MapListItem(StockDocument d)
        {
            return new DeliveryOrderListItemDto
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

        private static DeliveryOrderDetailDto MapDetail(StockDocument d)
        {
            return new DeliveryOrderDetailDto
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
                    .Select(i => new DeliveryOrderItemDto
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
