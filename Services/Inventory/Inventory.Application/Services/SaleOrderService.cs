using BuildingBlocks.Exceptions;
using Inventory.Application.DTOs;
using Inventory.Application.IRepositories;
using Inventory.Application.IServices;
using Inventory.Domain.Common.Constants;
using Inventory.Domain.Entities;

namespace Inventory.Application.Services
{
    public class SaleOrderService : ISaleOrderService
    {
        private static readonly string Pending = SaleOrderStatus.Pending.ToString().ToLowerInvariant();
        private static readonly string Done = SaleOrderStatus.Done.ToString().ToLowerInvariant();
        private static readonly string Cancelled = SaleOrderStatus.Cancelled.ToString().ToLowerInvariant();

        private readonly IUnitOfWork _unitOfWork;

        public SaleOrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // ===== QUERY =====

        public async Task<PagedResultDto<SaleOrderListItemDto>> GetAllAsync(string? status, int page, int pageSize)
        {
            if (page <= 0) throw new BadRequestException("page must be greater than 0.");
            if (pageSize <= 0) throw new BadRequestException("pageSize must be greater than 0.");

            var all = await _unitOfWork.SaleOrder.GetAllAsync();
            var list = all.AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                var normalized = status.Trim().ToLowerInvariant();
                list = list.Where(x => x.Status == normalized);
            }

            var filtered = list.ToList();
            var totalItems = filtered.Count;
            var totalPages = totalItems == 0 ? 0 : (int)Math.Ceiling(totalItems / (double)pageSize);

            var items = filtered
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(MapListItem)
                .ToList();

            return new PagedResultDto<SaleOrderListItemDto>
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

        public async Task<SaleOrderDetailDto> GetByIdAsync(int id)
        {
            var order = await GetOrderWithItemsOrThrow(id);
            var stockDoc = await FindLinkedStockDocument(id);
            return MapDetail(order, stockDoc?.Id);
        }

        public async Task<SaleOrderStatusCountDto> GetStatusCountAsync()
        {
            return new SaleOrderStatusCountDto
            {
                Pending = await _unitOfWork.SaleOrder.CountByStatusAsync(Pending),
                Done = await _unitOfWork.SaleOrder.CountByStatusAsync(Done),
                Cancelled = await _unitOfWork.SaleOrder.CountByStatusAsync(Cancelled)
            };
        }

        // ===== CREATE =====

        public async Task<SaleOrderDetailDto> CreateAsync(CreateSaleOrderDto dto)
        {
            if (dto.CustomerId <= 0) throw new BadRequestException("CustomerId is required.");

            var customer = await _unitOfWork.Customer.GetByIdAsync(dto.CustomerId);
            if (customer == null) throw new NotFoundException("Customer not found.");

            var now = DateTime.UtcNow;
            var orderNo = await GenerateOrderNoAsync();

            var order = new SaleOrder
            {
                OrderNo = orderNo,
                CustomerId = dto.CustomerId,
                Status = Pending,
                TotalAmount = 0,
                CreatedAt = now
            };

            await _unitOfWork.SaleOrder.AddAsync(order);
            await _unitOfWork.SaveChangesAsync();

            decimal totalAmount = 0;
            foreach (var itemDto in dto.Items)
            {
                await ValidateProduct(itemDto.ProductId);
                if (itemDto.OrderedQty <= 0) throw new BadRequestException("OrderedQty must be greater than 0.");
                if (itemDto.UnitPrice < 0) throw new BadRequestException("UnitPrice must not be negative.");

                var subtotal = itemDto.OrderedQty * itemDto.UnitPrice;
                var item = new SaleOrderItem
                {
                    SaleOrderId = order.Id,
                    ProductId = itemDto.ProductId,
                    OrderedQty = itemDto.OrderedQty,
                    ShippedQty = 0,
                    UnitPrice = itemDto.UnitPrice,
                    Subtotal = subtotal
                };
                totalAmount += subtotal;
                await _unitOfWork.SaleOrderItem.AddAsync(item);
            }

            order.TotalAmount = totalAmount;
            await _unitOfWork.SaleOrder.UpdateAsync(order);

            // Tạo StockDocument liên kết
            var stockDoc = new StockDocument
            {
                DocumentNo = $"SD/SO/{order.Id:D5}",
                DocumentType = "sale_order",
                ReferenceType = "sale_order",
                ReferenceId = order.Id,
                Origin = $"Sale Order {orderNo}",
                Status = Pending,
                CreatedAt = now
            };
            await _unitOfWork.StockDocument.AddAsync(stockDoc);
            await _unitOfWork.SaveChangesAsync();

            // Tạo StockTransactions cho từng item
            var createdOrder = await GetOrderWithItemsOrThrow(order.Id);
            foreach (var item in createdOrder.SaleOrderItems)
            {
                var transaction = new StockTransaction
                {
                    DocumentId = stockDoc.Id,
                    ProductId = item.ProductId,
                    PlannedQty = item.OrderedQty,
                    ActualQty = 0,
                    ReservedQty = 0,
                    TransactionType = "sale_order",
                    Status = Pending,
                    CreatedAt = now
                };
                await _unitOfWork.StockTransaction.AddAsync(transaction);
            }
            await _unitOfWork.SaveChangesAsync();

            return MapDetail(createdOrder, stockDoc.Id);
        }

        // ===== UPDATE HEADER =====

        public async Task<SaleOrderDetailDto> UpdateAsync(int id, UpdateSaleOrderDto dto)
        {
            var order = await GetOrderOrThrow(id);
            EnsurePending(order.Status);

            if (dto.CustomerId.HasValue && dto.CustomerId.Value > 0)
            {
                var customer = await _unitOfWork.Customer.GetByIdAsync(dto.CustomerId.Value);
                if (customer == null) throw new NotFoundException("Customer not found.");
                order.CustomerId = dto.CustomerId.Value;
            }

            await _unitOfWork.SaleOrder.UpdateAsync(order);
            await _unitOfWork.SaveChangesAsync();

            var updated = await GetOrderWithItemsOrThrow(id);
            var stockDoc = await FindLinkedStockDocument(id);
            return MapDetail(updated, stockDoc?.Id);
        }

        // ===== DELETE =====

        public async Task DeleteAsync(int id)
        {
            var order = await GetOrderWithItemsOrThrow(id);
            EnsurePending(order.Status);

            // Xóa StockTransactions + StockDocument liên kết
            var stockDoc = await FindLinkedStockDocument(id);
            if (stockDoc != null)
            {
                var docWithDetails = await _unitOfWork.StockDocument.GetByIdWithDetailsAsync(stockDoc.Id);
                if (docWithDetails != null)
                {
                    foreach (var t in docWithDetails.StockTransactions.ToList())
                        await _unitOfWork.StockTransaction.DeleteAsync(t);
                    await _unitOfWork.StockDocument.DeleteAsync(docWithDetails);
                }
            }

            foreach (var item in order.SaleOrderItems.ToList())
                await _unitOfWork.SaleOrderItem.DeleteAsync(item);

            await _unitOfWork.SaleOrder.DeleteAsync(order);
            await _unitOfWork.SaveChangesAsync();
        }

        // ===== CRUD ITEMS =====

        public async Task<SaleOrderDetailDto> AddItemAsync(int orderId, SaleOrderItemUpsertDto dto)
        {
            var order = await GetOrderOrThrow(orderId);
            EnsurePending(order.Status);
            await ValidateProduct(dto.ProductId);
            if (dto.OrderedQty <= 0) throw new BadRequestException("OrderedQty must be greater than 0.");
            if (dto.UnitPrice < 0) throw new BadRequestException("UnitPrice must not be negative.");

            var subtotal = dto.OrderedQty * dto.UnitPrice;
            var item = new SaleOrderItem
            {
                SaleOrderId = orderId,
                ProductId = dto.ProductId,
                OrderedQty = dto.OrderedQty,
                ShippedQty = 0,
                UnitPrice = dto.UnitPrice,
                Subtotal = subtotal
            };
            await _unitOfWork.SaleOrderItem.AddAsync(item);

            // Sync: thêm StockTransaction tương ứng
            var stockDoc = await FindLinkedStockDocument(orderId);
            if (stockDoc != null)
            {
                var transaction = new StockTransaction
                {
                    DocumentId = stockDoc.Id,
                    ProductId = dto.ProductId,
                    PlannedQty = dto.OrderedQty,
                    ActualQty = 0,
                    ReservedQty = 0,
                    TransactionType = "sale_order",
                    Status = Pending,
                    CreatedAt = DateTime.UtcNow
                };
                await _unitOfWork.StockTransaction.AddAsync(transaction);
            }

            await RecalculateTotal(orderId);
            await _unitOfWork.SaveChangesAsync();

            var updated = await GetOrderWithItemsOrThrow(orderId);
            return MapDetail(updated, stockDoc?.Id);
        }

        public async Task<SaleOrderDetailDto> UpdateItemAsync(int orderId, int itemId, SaleOrderItemUpsertDto dto)
        {
            var order = await GetOrderOrThrow(orderId);
            EnsurePending(order.Status);

            var item = await _unitOfWork.SaleOrderItem.GetByIdAsync(itemId);
            if (item == null || item.SaleOrderId != orderId)
                throw new NotFoundException("Sale order item not found.");

            await ValidateProduct(dto.ProductId);
            if (dto.OrderedQty <= 0) throw new BadRequestException("OrderedQty must be greater than 0.");
            if (dto.UnitPrice < 0) throw new BadRequestException("UnitPrice must not be negative.");

            // Cập nhật StockTransaction tương ứng
            var stockDoc = await FindLinkedStockDocument(orderId);
            if (stockDoc != null)
            {
                var docDetail = await _unitOfWork.StockDocument.GetByIdWithDetailsAsync(stockDoc.Id);
                if (docDetail != null)
                {
                    var matchingTx = docDetail.StockTransactions
                        .FirstOrDefault(t => t.ProductId == item.ProductId);
                    if (matchingTx != null)
                    {
                        matchingTx.ProductId = dto.ProductId;
                        matchingTx.PlannedQty = dto.OrderedQty;
                        await _unitOfWork.StockTransaction.UpdateAsync(matchingTx);
                    }
                }
            }

            item.ProductId = dto.ProductId;
            item.OrderedQty = dto.OrderedQty;
            item.UnitPrice = dto.UnitPrice;
            item.Subtotal = dto.OrderedQty * dto.UnitPrice;
            await _unitOfWork.SaleOrderItem.UpdateAsync(item);

            await RecalculateTotal(orderId);
            await _unitOfWork.SaveChangesAsync();

            var updated = await GetOrderWithItemsOrThrow(orderId);
            return MapDetail(updated, stockDoc?.Id);
        }

        public async Task<SaleOrderDetailDto> DeleteItemAsync(int orderId, int itemId)
        {
            var order = await GetOrderOrThrow(orderId);
            EnsurePending(order.Status);

            var item = await _unitOfWork.SaleOrderItem.GetByIdAsync(itemId);
            if (item == null || item.SaleOrderId != orderId)
                throw new NotFoundException("Sale order item not found.");

            // Xóa StockTransaction tương ứng
            var stockDoc = await FindLinkedStockDocument(orderId);
            if (stockDoc != null)
            {
                var docDetail = await _unitOfWork.StockDocument.GetByIdWithDetailsAsync(stockDoc.Id);
                if (docDetail != null)
                {
                    var matchingTx = docDetail.StockTransactions
                        .FirstOrDefault(t => t.ProductId == item.ProductId);
                    if (matchingTx != null)
                        await _unitOfWork.StockTransaction.DeleteAsync(matchingTx);
                }
            }

            await _unitOfWork.SaleOrderItem.DeleteAsync(item);
            await RecalculateTotal(orderId);
            await _unitOfWork.SaveChangesAsync();

            var updated = await GetOrderWithItemsOrThrow(orderId);
            return MapDetail(updated, stockDoc?.Id);
        }

        // ===== COMPLETE (pending → done) =====

        public async Task<SaleOrderDetailDto> CompleteAsync(int id)
        {
            var order = await GetOrderWithItemsOrThrow(id);
            EnsurePending(order.Status);

            if (!order.SaleOrderItems.Any())
                throw new BadRequestException("Sale order must have at least one item.");

            var stockDoc = await FindLinkedStockDocument(id);
            if (stockDoc == null)
                throw new BadRequestException("Linked stock document not found.");

            var docDetail = await _unitOfWork.StockDocument.GetByIdWithDetailsAsync(stockDoc.Id);
            if (docDetail == null)
                throw new BadRequestException("Stock document details not found.");

            // Check available inventory trước khi trừ kho
            foreach (var item in order.SaleOrderItems)
            {
                var fromLocationId = docDetail.FromLocationId;
                if (!fromLocationId.HasValue)
                    throw new BadRequestException("Stock document has no from location set. Cannot check inventory.");

                var inventory = await _unitOfWork.CurrentInventory.GetByProductLocationLotAsync(
                    item.ProductId, fromLocationId.Value, null);
                var available = (inventory?.Quantity ?? 0) - (inventory?.ReservedQuantity ?? 0);

                if (available < item.OrderedQty)
                    throw new BadRequestException($"Insufficient stock for product {item.ProductId}. Required {item.OrderedQty}, available {available}.");
            }

            var now = DateTime.UtcNow;

            // Trừ kho thực tế
            foreach (var item in order.SaleOrderItems)
            {
                var fromLocationId = docDetail.FromLocationId!.Value;
                var inventory = await _unitOfWork.CurrentInventory.GetByProductLocationLotAsync(
                    item.ProductId, fromLocationId, null);

                if (inventory == null)
                    throw new NotFoundException($"Inventory not found for product {item.ProductId}.");

                inventory.Quantity = (inventory.Quantity ?? 0) - item.OrderedQty;
                await _unitOfWork.CurrentInventory.UpdateAsync(inventory);

                item.ShippedQty = item.OrderedQty;
                await _unitOfWork.SaleOrderItem.UpdateAsync(item);
            }

            // Cập nhật trạng thái Order
            order.Status = Done;
            order.CompletedAt = now;
            await _unitOfWork.SaleOrder.UpdateAsync(order);

            // Cập nhật trạng thái StockDocument + Transactions
            docDetail.Status = Done;
            docDetail.CompletedAt = now;
            foreach (var t in docDetail.StockTransactions)
            {
                t.Status = Done;
                t.ActualQty = t.PlannedQty;
                t.CompletedAt = now;
                await _unitOfWork.StockTransaction.UpdateAsync(t);
            }
            await _unitOfWork.StockDocument.UpdateAsync(docDetail);

            await _unitOfWork.SaveChangesAsync();

            var result = await GetOrderWithItemsOrThrow(id);
            return MapDetail(result, stockDoc.Id);
        }

        // ===== CANCEL (pending → cancelled) =====

        public async Task<SaleOrderDetailDto> CancelAsync(int id)
        {
            var order = await GetOrderOrThrow(id);
            if (order.Status == Done)
                throw new BadRequestException("Completed sale order cannot be cancelled.");
            if (order.Status == Cancelled)
                throw new BadRequestException("Sale order is already cancelled.");

            order.Status = Cancelled;
            await _unitOfWork.SaleOrder.UpdateAsync(order);

            var stockDoc = await FindLinkedStockDocument(id);
            if (stockDoc != null)
            {
                var docDetail = await _unitOfWork.StockDocument.GetByIdWithDetailsAsync(stockDoc.Id);
                if (docDetail != null)
                {
                    docDetail.Status = Cancelled;
                    foreach (var t in docDetail.StockTransactions)
                    {
                        t.Status = Cancelled;
                        await _unitOfWork.StockTransaction.UpdateAsync(t);
                    }
                    await _unitOfWork.StockDocument.UpdateAsync(docDetail);
                }
            }

            await _unitOfWork.SaveChangesAsync();

            var result = await GetOrderWithItemsOrThrow(id);
            return MapDetail(result, stockDoc?.Id);
        }

        // ===== PRIVATE HELPERS =====

        private async Task<string> GenerateOrderNoAsync()
        {
            var all = await _unitOfWork.SaleOrder.GetAllAsync();
            var next = all.Count() + 1;
            return $"SO/{next:D5}";
        }

        private async Task<SaleOrder> GetOrderOrThrow(int id)
        {
            if (id <= 0) throw new BadRequestException("Id is invalid.");
            var order = await _unitOfWork.SaleOrder.GetByIdAsync(id);
            if (order == null) throw new NotFoundException("Sale order not found.");
            return order;
        }

        private async Task<SaleOrder> GetOrderWithItemsOrThrow(int id)
        {
            if (id <= 0) throw new BadRequestException("Id is invalid.");
            var order = await _unitOfWork.SaleOrder.GetByIdWithItemsAsync(id);
            if (order == null) throw new NotFoundException("Sale order not found.");
            return order;
        }

        private async Task ValidateProduct(int productId)
        {
            var product = await _unitOfWork.Product.GetByIdAsync(productId);
            if (product == null) throw new NotFoundException($"Product {productId} not found.");
        }

        private static void EnsurePending(string? status)
        {
            if (status != Pending)
                throw new BadRequestException("Operation only allowed when sale order is in pending status.");
        }

        private async Task RecalculateTotal(int orderId)
        {
            var order = await GetOrderWithItemsOrThrow(orderId);
            order.TotalAmount = order.SaleOrderItems.Sum(x => x.Subtotal);
            await _unitOfWork.SaleOrder.UpdateAsync(order);
        }

        private async Task<StockDocument?> FindLinkedStockDocument(int orderId)
        {
            var allDocs = await _unitOfWork.StockDocument.GetAllAsync();
            return allDocs.FirstOrDefault(d =>
                d.ReferenceType == "sale_order" && d.ReferenceId == orderId);
        }

        // ===== MAPPING =====

        private static SaleOrderListItemDto MapListItem(SaleOrder o)
        {
            return new SaleOrderListItemDto
            {
                Id = o.Id,
                OrderNo = o.OrderNo,
                CustomerId = o.CustomerId,
                CustomerName = o.Customer?.CustomerName,
                Status = o.Status,
                TotalAmount = o.TotalAmount,
                CreatedAt = o.CreatedAt,
                ConfirmedAt = o.ConfirmedAt,
                CompletedAt = o.CompletedAt
            };
        }

        private static SaleOrderDetailDto MapDetail(SaleOrder o, int? stockDocumentId)
        {
            return new SaleOrderDetailDto
            {
                Id = o.Id,
                OrderNo = o.OrderNo,
                CustomerId = o.CustomerId,
                CustomerName = o.Customer?.CustomerName,
                Status = o.Status,
                TotalAmount = o.TotalAmount,
                CreatedAt = o.CreatedAt,
                ConfirmedAt = o.ConfirmedAt,
                CompletedAt = o.CompletedAt,
                StockDocumentId = stockDocumentId,
                Items = o.SaleOrderItems
                    .OrderBy(x => x.Id)
                    .Select(i => new SaleOrderItemDto
                    {
                        Id = i.Id,
                        ProductId = i.ProductId,
                        ProductName = i.Product?.Name,
                        OrderedQty = i.OrderedQty,
                        ShippedQty = i.ShippedQty,
                        UnitPrice = i.UnitPrice,
                        Subtotal = i.Subtotal
                    })
                    .ToList()
            };
        }
    }
}
