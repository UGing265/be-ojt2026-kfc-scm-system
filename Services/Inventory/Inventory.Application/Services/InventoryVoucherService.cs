using Inventory.Application.DTOs;
using Inventory.Application.DTOs.InventoryAdjustment;
using Inventory.Application.IServices;
using Inventory.Application.Services;
using Inventory.Domain.Common.Constants;
using Inventory.Domain.Entities;

namespace Inventory.Application.Services
{
    public class InventoryVoucherService : IInventoryVoucherService
    {
        private readonly ICurrentInventoryService _currentInventoryService;
        private readonly IInventoryAdjustmentService _adjustmentService;
        private readonly IInventoryAdjustmentItemService _adjustmentItemService;
        private readonly IStockDocumentService _stockDocumentService;
        private readonly IStockTransactionService _stockTransactionService;
        private readonly IProductService _productService;
        private readonly IWarehouseService _warehouse;
        private readonly ILocationService _locationService;

        public InventoryVoucherService(
            ICurrentInventoryService currentInventoryService,
            IInventoryAdjustmentService adjustmentService,
            IInventoryAdjustmentItemService adjustmentItemService,
            IStockDocumentService stockDocumentService,
            IStockTransactionService stockTransactionService,
            IProductService productService,
            IWarehouseService warehouse,
            ILocationService locationService)
        {
            _currentInventoryService = currentInventoryService;
            _adjustmentService = adjustmentService;
            _adjustmentItemService = adjustmentItemService;
            _stockDocumentService = stockDocumentService;
            _stockTransactionService = stockTransactionService;
            _productService = productService;
            _warehouse = warehouse;
            _locationService = locationService;
        }

        public async Task<List<Location>> GetLocationsByManagerId(int? managerId, int? userId, int? warehouseId = null)
        {
            int id;

            if (managerId.HasValue && managerId.Value > 0)
            {
                id = managerId.Value;
            }
            else if (userId.HasValue && userId.Value > 0)
            {
                id = userId.Value;
            }
            else
            {
                throw new ArgumentException("Phải có managerId hoặc userId hợp lệ");
            }


            List<Warehouse> warehouses;

            if (managerId.HasValue && managerId.Value > 0)
            {
                warehouses = await _warehouse.GetWarehousesByManagerIdAsync(managerId.Value);
                if (warehouses == null || !warehouses.Any())
                    throw new KeyNotFoundException($"Không tìm thấy kho nào cho manager {managerId}");
            }
            else
            {
                warehouses = await _warehouse.GetWarehousesByManagerIdAsync(userId.Value);
                if (warehouses == null || !warehouses.Any())
                    throw new KeyNotFoundException($"Không tìm thấy kho nào cho user {userId}");
            }

            if (warehouseId.HasValue)
            {
                var warehouse = warehouses.FirstOrDefault(w => w.Id == warehouseId.Value)
                                ?? throw new KeyNotFoundException($"Manager/User không quản lý kho {warehouseId}");
                var locations = await _locationService.GetLocationByWarehouseIdAsync(warehouse.Id);
                if (locations == null || !locations.Any())
                    throw new KeyNotFoundException($"Kho {warehouse.Id} không có vị trí nào");
                return locations.ToList();
            }
            else
            {
                var allLocations = new List<Location>();
                foreach (var wh in warehouses)
                {
                    var locs = await _locationService.GetLocationByWarehouseIdAsync(wh.Id);
                    if (locs != null && locs.Any())
                        allLocations.AddRange(locs);
                }

                if (!allLocations.Any())
                    throw new KeyNotFoundException("Không tìm thấy vị trí nào trong các kho manager quản lý");

                return allLocations;
            }
        }

        public async Task<List<CurrentInventory>> GetCurrentInventoriesByManagerOrUser(
       int? managerId, int? userId, int? warehouseId = null)
        {
            int id;

            if (managerId.HasValue && managerId.Value > 0)
            {
                id = managerId.Value;
            }
            else if (userId.HasValue && userId.Value > 0)
            {
                id = userId.Value;
            }
            else
            {
                throw new ArgumentException("Phải có managerId hoặc userId hợp lệ");
            }


            List<Warehouse> warehouses;

            if (managerId.HasValue && managerId.Value > 0)
            {
                warehouses = await _warehouse.GetWarehousesByManagerIdAsync(managerId.Value);
                if (warehouses == null || !warehouses.Any())
                    throw new KeyNotFoundException($"Không tìm thấy kho nào cho manager {managerId}");
            }
            else
            {
                warehouses = await _warehouse.GetWarehousesByManagerIdAsync(userId.Value);
                if (warehouses == null || !warehouses.Any())
                    throw new KeyNotFoundException($"Không tìm thấy kho nào cho user {userId}");
            }

            List<Location> locations;

            if (warehouseId.HasValue)
            {
                var warehouse = warehouses.FirstOrDefault(w => w.Id == warehouseId.Value)
                                ?? throw new KeyNotFoundException($"Manager/User không quản lý kho {warehouseId}");

                locations = await _locationService.GetLocationByWarehouseIdAsync(warehouse.Id);
                if (locations == null || !locations.Any())
                    throw new KeyNotFoundException($"Kho {warehouse.Id} không có vị trí nào");
            }
            else
            {
                locations = new List<Location>();
                foreach (var wh in warehouses)
                {
                    var locs = await _locationService.GetLocationByWarehouseIdAsync(wh.Id);
                    if (locs != null && locs.Any())
                        locations.AddRange(locs);
                }

                if (!locations.Any())
                    throw new KeyNotFoundException("Không tìm thấy vị trí nào trong các kho manager quản lý");
            }

            var inventories = await _currentInventoryService.GetCurrentInventoriesByLocationIds(
                locations.Select(l => l.Id).ToList());

            if (inventories == null || !inventories.Any())
                throw new KeyNotFoundException("Không tìm thấy inventory nào");

            return inventories.ToList();
        }

        public async Task<List<CreateVoucherResponse>> CreateInventoryVoucher(
         CreateVoucherRequest request, int? managerId, int? userId)
        {
            if (request == null || request.Items == null || !request.Items.Any())
                throw new ArgumentException("Danh sách kiểm kê không được rỗng");

            if (!managerId.HasValue && (!userId.HasValue || userId.Value <= 0))
                throw new ArgumentException("Phải có managerId hoặc userId hợp lệ");

            int assigneeId;
            if (managerId == null)
            {
                assigneeId = request.AssigneeId ?? throw new ArgumentException("Manager phải chọn nhân viên để gán");
            }
            else
            {
                assigneeId = userId.Value;
            }

            List<Warehouse> warehouses = managerId.HasValue && managerId.Value > 0
                ? await _warehouse.GetWarehousesByManagerIdAsync(managerId.Value)
                : await _warehouse.GetWarehousesByManagerIdAsync(userId.Value);

            if (warehouses == null || !warehouses.Any())
                throw new KeyNotFoundException("Không tìm thấy kho nào cho user/manager");

            var allLocations = new List<Location>();
            foreach (var wh in warehouses)
            {
                var locs = await _locationService.GetLocationByWarehouseIdAsync(wh.Id);
                if (locs != null && locs.Any())
                    allLocations.AddRange(locs);
            }

            if (!allLocations.Any())
                throw new KeyNotFoundException("Không tìm thấy vị trí nào trong các kho manager quản lý");

            var inventoryIds = request.Items.Select(i => i.InventoryId).ToList();
            var inventories = await _currentInventoryService.GetCurrentInventoryByIds(inventoryIds);
            if (inventories == null || !inventories.Any())
                throw new KeyNotFoundException("Không tìm thấy dữ liệu kiểm kê");

            var locationIds = allLocations.Select(l => l.Id).ToHashSet();
            if (inventories.Any(inv => !locationIds.Contains(inv.LocationId ?? 0)))
                throw new InvalidOperationException("Danh sách kiểm kê phải thuộc các warehouse mà manager quản lý");

            var adjustment = await _adjustmentService.CreateAdjustment()
                             ?? throw new InvalidOperationException("Không thể tạo phiếu kiểm kê");
            adjustment.Status = "Draft";
            adjustment.AssigneeId = assigneeId;

            var commonLocationId = inventories.First().LocationId.Value;
            var stockDocDto = new CreateStockDocumentDto
            {
                FromLocationId = commonLocationId,
                ToLocationId = commonLocationId,
                ReferenceId = adjustment.Id,
                DocumentType = StockDocumentType.Adjustment.ToString(),
            };
            var stockDoc = await _stockDocumentService.CreateStockDocument(stockDocDto)
                           ?? throw new InvalidOperationException("Không thể tạo chứng từ kiểm kê");

            var responseList = new List<CreateVoucherResponse>();

            foreach (var item in request.Items)
            {
                var inv = inventories.First(i => i.Id == item.InventoryId);

                var countedQty = item.CountedQty ?? 0;

                var adjItem = new InventoryAdjustmentItem
                {
                    AdjustmentId = adjustment.Id,
                    ProductId = inv.ProductId.Value,
                    LocationId = inv.LocationId.Value,
                    LotId = inv.LotId,
                    SystemQty = inv.Quantity,
                    CountedQty = item.CountedQty,
                    DifferenceQty = countedQty - (inv.Quantity ?? 0),
                };

                await _adjustmentItemService.CreateAdjustmentItem(adjItem);

                var product = await _productService.GetByIdAsync(inv.ProductId.Value)
                              ?? throw new KeyNotFoundException($"Không tìm thấy sản phẩm {inv.ProductId}");

                var stockTran = new StockTransaction
                {
                    DocumentId = stockDoc.Id,
                    ProductId = adjItem.ProductId,
                    UomId = product.BaseUomId,
                    FromLocationId = inv.LocationId.Value,
                    ToLocationId = inv.LocationId.Value,
                    PlannedQty = adjItem.SystemQty ?? 0,
                    ActualQty = adjItem.CountedQty ?? 0,
                    ReservedQty = inv.ReservedQuantity ?? 0,
                    LotId = adjItem.LotId,
                    TransactionType = StockTransactionType.Adjustment.ToString(),
                    Status = StockTransactionStatus.Draft.ToString(),
                    CreatedAt = DateTime.UtcNow,
                };

                var savedTran = await _stockTransactionService.CreateStockTransaction(stockTran)
                                ?? throw new InvalidOperationException("Không thể tạo giao dịch kiểm kê");
                responseList.Add(new CreateVoucherResponse
                {
                    InventoryId = inv.Id,
                    ProductId = inv.ProductId.Value,
                    TransactionId = savedTran.Id,
                    SystemQty = adjItem.SystemQty ?? 0,
                    CountQty = adjItem.CountedQty ?? 0,
                    Different = adjItem.DifferenceQty ?? 0,
                    Status = "Draft",
                    AssigneeId = assigneeId,
                    CreatedAt = savedTran.CreatedAt ?? DateTime.UtcNow,
                    DocNo = stockDoc.DocumentNo,
                    warehouseCode = (int)inv.Location.WarehouseId
                });
            }

            return responseList;
        }
        public async Task<List<CompleteVoucherResponse>> CompleteInventoryVoucher(
            CompleteAdjustmentDto request, int? managerId, int? userId)
        {
            if (request == null || request.CompleteAdjustmentLists == null || !request.CompleteAdjustmentLists.Any())
                throw new ArgumentException("Danh sách kiểm kê không được rỗng");

            if (!managerId.HasValue && (!userId.HasValue || userId.Value <= 0))
                throw new ArgumentException("Phải có managerId hoặc userId hợp lệ");

            int assigneeId = managerId == null
                ? request.AssigneeId ?? throw new ArgumentException("Manager phải chọn nhân viên để gán")
                : userId.Value;

            var warehouses = managerId.HasValue
                ? await _warehouse.GetWarehousesByManagerIdAsync(managerId.Value)
                : await _warehouse.GetWarehousesByManagerIdAsync(userId.Value);

            if (warehouses == null || !warehouses.Any())
                throw new KeyNotFoundException("Không tìm thấy kho cho user/manager");

            var allLocations = new List<Location>();
            foreach (var wh in warehouses)
            {
                var locs = await _locationService.GetLocationByWarehouseIdAsync(wh.Id);
                if (locs != null && locs.Any()) allLocations.AddRange(locs);
            }
            if (!allLocations.Any())
                throw new KeyNotFoundException("Không tìm thấy vị trí nào trong các kho manager quản lý");

            var inventoryIds = request.CompleteAdjustmentLists.Select(x => x.InventoryId).ToList();
            var inventories = await _currentInventoryService.GetCurrentInventoryByIds(inventoryIds);
            if (inventories == null || !inventories.Any())
                throw new KeyNotFoundException("Không tìm thấy dữ liệu kiểm kê");

            var locationIds = allLocations.Select(l => l.Id).ToHashSet();
            if (inventories.Any(inv => !locationIds.Contains(inv.LocationId ?? 0)))
                throw new InvalidOperationException("Danh sách kiểm kê phải thuộc các warehouse mà manager quản lý");

            var responseList = new List<CompleteVoucherResponse>();

            foreach (var item in request.CompleteAdjustmentLists)
            {
                var inv = await _currentInventoryService.GetCurrentInventoryById(item.InventoryId)
                          ?? throw new KeyNotFoundException($"Không tìm thấy Inventory {item.InventoryId}");

                var tx = await _stockTransactionService.GetTransactionById(item.TransactionId)
                         ?? throw new KeyNotFoundException($"Không tìm thấy Transaction {item.TransactionId}");

                tx.ActualQty = item.Quantity;
                tx.Status = StockTransactionStatus.Completed.ToString();
                tx.CompletedAt = DateTime.UtcNow;
                await _stockTransactionService.UpdateStockTransaction(tx);

                var stockDoc = await _stockDocumentService.GetStockDocumentById(tx.DocumentId.Value)
                               ?? throw new KeyNotFoundException($"Không tìm thấy StockDocument {tx.DocumentId}");
                stockDoc.Origin = request.Origin;
                stockDoc.Status = StockDocumentStatus.Completed.ToString();
                stockDoc.CompletedAt = DateTime.UtcNow;
                await _stockDocumentService.UpdateStockDocument(stockDoc);

                var adjustment = await _adjustmentService.GetById(stockDoc.ReferenceId.Value)
                                 ?? throw new KeyNotFoundException($"Không tìm thấy Adjustment {stockDoc.ReferenceId}");
                adjustment.CompletedAt = DateTime.UtcNow;
                adjustment.Status = "Completed";
                adjustment.AssigneeId = assigneeId;
                await _adjustmentService.CompleteAdjustment(adjustment.Id);

                var adjItem = await _adjustmentItemService.GetByAdjustmentAndProduct(adjustment.Id, tx.ProductId.Value)
                              ?? throw new KeyNotFoundException($"Không tìm thấy AdjustmentItem cho Adjustment {adjustment.Id} và Product {tx.ProductId}");

                var systemQty = adjItem.SystemQty ?? 0;
                var countQty = item.Quantity;
                var differenceQty = countQty - systemQty;

                adjItem.CountedQty = countQty;
                adjItem.DifferenceQty = differenceQty;
                await _adjustmentItemService.UpdateCount(adjItem.Id, countQty);

                var currentInv = await _currentInventoryService.GetCurrentInventoryByLotIdAndProductIdAndLocationId(
                    tx.ProductId.Value, tx.LotId ?? 0, tx.FromLocationId.Value);

                if (currentInv == null)
                    throw new KeyNotFoundException($"Không tìm thấy CurrentInventory cho Product {tx.ProductId}, Lot {adjItem.LotId}, Location {adjItem.LocationId}");

                await _currentInventoryService.UpdateQuantity(currentInv.Id, countQty);

                responseList.Add(new CompleteVoucherResponse
                {
                    TransactionId = tx.Id,
                    InventoryId = inv.Id,
                    ProductId = tx.ProductId.Value,
                    SystemQty = systemQty,
                    CountQty = countQty,
                    Different = differenceQty,
                    CreatedAt = tx.CreatedAt ?? DateTime.UtcNow,
                    CompletedAt = tx.CompletedAt ?? DateTime.UtcNow,
                    Status = "Completed",
                    AssigneeId = assigneeId,
                    DocNo = stockDoc.DocumentNo,
                    warehouseCode = (int)inv.Location.WarehouseId
                });
            }

            return responseList;
        }
        public async Task<List<DocumentVoucherResponse>> GetInventoryAdjustmentByAssigneeIdAsync(
        int assigneeId, string? status = null, int? lotId = null, int? locationId = null, int? warehouseId = null)
        {
            if (assigneeId <= 0)
                throw new ArgumentException("AssigneeId không hợp lệ");

            var adjustments = await _adjustmentService.GetInventoryAdjustmentByAssigneeIdAsync(assigneeId);
            if (adjustments == null || !adjustments.Any())
                throw new KeyNotFoundException($"Không tìm thấy phiếu kiểm kê nào cho assignee {assigneeId}");

            if (!string.IsNullOrEmpty(status))
                adjustments = adjustments.Where(a => string.Equals(a.Status, status, StringComparison.OrdinalIgnoreCase)).ToList();

            var responseList = new List<DocumentVoucherResponse>();

            foreach (var adj in adjustments)
            {
                var adjItems = await _adjustmentItemService.GetItemsByAdjustmentId(adj.Id);

                // filter theo Lot, Location, Warehouse nếu có
                if (lotId.HasValue)
                    adjItems = adjItems.Where(i => i.LotId == lotId.Value).ToList();

                if (locationId.HasValue)
                    adjItems = adjItems.Where(i => i.LocationId == locationId.Value).ToList();

                if (warehouseId.HasValue)
                {
                    var locs = await _locationService.GetLocationByWarehouseIdAsync(warehouseId.Value);
                    var locIds = locs.Select(l => l.Id).ToHashSet();
                    adjItems = adjItems.Where(i => locIds.Contains(i.LocationId ?? 0)).ToList();
                }

                if (!adjItems.Any()) continue;

                var stockDoc = await _stockDocumentService.GetStockDocumentByReferenceId(adj.Id);
                if (stockDoc == null) continue;

                var docResponse = new DocumentVoucherResponse
                {
                    DocNo = stockDoc.DocumentNo ?? string.Empty,
                    WarehouseCode = adjItems.FirstOrDefault()?.LocationId ?? 0,
                    Transactions = new List<CompleteVoucherResponse>()
                };

                foreach (var item in adjItems)
                {
                    var tx = await _stockTransactionService.GetByProductLocationLot(item.ProductId ?? 0, item.LocationId ?? 0, item.LotId);
                    if (tx == null) continue;

                    var currentInv = await _currentInventoryService.GetCurrentInventoryByLotIdAndProductIdAndLocationId(
                        item.ProductId ?? 0, item.LotId ?? 0, item.LocationId ?? 0);

                    var systemQty = item.SystemQty ?? 0;
                    var countQty = item.CountedQty ?? 0;
                    var differenceQty = countQty - systemQty;

                    docResponse.Transactions.Add(new CompleteVoucherResponse
                    {
                        TransactionId = tx.Id,
                        InventoryId = currentInv?.Id ?? 0,
                        ProductId = item.ProductId ?? 0,
                        SystemQty = systemQty,
                        CountQty = countQty,
                        Different = differenceQty,
                        CreatedAt = tx.CreatedAt ?? DateTime.UtcNow,
                        CompletedAt = adj.Status == "Completed" ? (adj.CompletedAt ?? DateTime.UtcNow) : DateTime.UtcNow,
                        Status = adj.Status ?? "Draft",
                        AssigneeId = adj.AssigneeId ?? 0,
                        DocNo = stockDoc.DocumentNo ?? string.Empty,
                        warehouseCode = item.LocationId ?? 0
                    });
                }

                responseList.Add(docResponse);
            }

            return responseList;
        }
        public async Task<List<DocumentVoucherResponse>> GetInventoryAdjustmentsForManagerAsync(
      int userId, int? managerId, string? status = null, int? lotId = null, int? locationId = null, int? warehouseId = null)
        {
            if (userId <= 0)
                throw new ArgumentException("UserId không hợp lệ");
            if (managerId != null)
                throw new InvalidOperationException("Account này là staff, không phải manager");
            var warehouses = await _warehouse.GetWarehousesByManagerIdAsync(userId);
            if (warehouses == null || !warehouses.Any())
                throw new KeyNotFoundException($"Không tìm thấy kho nào cho manager {userId}");
            if (warehouseId.HasValue)
            {
                var warehouse = warehouses.FirstOrDefault(w => w.Id == warehouseId.Value);
                if (warehouse == null)
                    throw new InvalidOperationException($"Manager {userId} không quản lý warehouse {warehouseId}");

                warehouses = new List<Warehouse> { warehouse };
            }
            var allLocations = new List<Location>();
            foreach (var wh in warehouses)
            {
                var locs = await _locationService.GetLocationByWarehouseIdAsync(wh.Id);
                if (locs != null && locs.Any())
                    allLocations.AddRange(locs);
            }

            var locationIds = allLocations.Select(l => l.Id).ToHashSet();

            var adjustments = await _adjustmentService.GetAllAdjustment();
            var filteredAdjustments = new List<InventoryAdjustment>();

            foreach (var adj in adjustments)
            {
                var adjItems = await _adjustmentItemService.GetItemsByAdjustmentId(adj.Id);

                if (adjItems.Any(item => locationIds.Contains(item.LocationId ?? 0)))
                {
                    filteredAdjustments.Add(adj);
                }
            }


            if (!string.IsNullOrEmpty(status))
                filteredAdjustments = filteredAdjustments
                    .Where(a => string.Equals(a.Status, status, StringComparison.OrdinalIgnoreCase))
                    .ToList();

            var responseList = new List<DocumentVoucherResponse>();

            foreach (var adj in filteredAdjustments)
            {
                var adjItems = await _adjustmentItemService.GetItemsByAdjustmentId(adj.Id);

                if (lotId.HasValue)
                    adjItems = adjItems.Where(i => i.LotId == lotId.Value).ToList();

                if (locationId.HasValue)
                    adjItems = adjItems.Where(i => i.LocationId == locationId.Value).ToList();

                if (!adjItems.Any()) continue;

                var stockDoc = await _stockDocumentService.GetStockDocumentByReferenceId(adj.Id);
                if (stockDoc == null) continue;

                var docResponse = new DocumentVoucherResponse
                {
                    DocNo = stockDoc.DocumentNo ?? string.Empty,
                    WarehouseCode = adjItems.FirstOrDefault()?.LocationId ?? 0,
                    Transactions = new List<CompleteVoucherResponse>()
                };

                foreach (var item in adjItems)
                {
                    var tx = await _stockTransactionService.GetByProductLocationLot(item.ProductId ?? 0, item.LocationId ?? 0, item.LotId);
                    if (tx == null) continue;

                    var currentInv = await _currentInventoryService.GetCurrentInventoryByLotIdAndProductIdAndLocationId(
                        item.ProductId ?? 0, item.LotId ?? 0, item.LocationId ?? 0);

                    var systemQty = item.SystemQty ?? 0;
                    var countQty = item.CountedQty ?? 0;
                    var differenceQty = countQty - systemQty;

                    docResponse.Transactions.Add(new CompleteVoucherResponse
                    {
                        TransactionId = tx.Id,
                        InventoryId = currentInv?.Id ?? 0,
                        ProductId = item.ProductId ?? 0,
                        SystemQty = systemQty,
                        CountQty = countQty,
                        Different = differenceQty,
                        CreatedAt = tx.CreatedAt ?? DateTime.UtcNow,
                        CompletedAt = adj.Status == "Completed" ? (adj.CompletedAt ?? DateTime.UtcNow) : DateTime.UtcNow,
                        Status = adj.Status ?? "Draft",
                        AssigneeId = adj.AssigneeId ?? 0,
                        DocNo = stockDoc.DocumentNo ?? string.Empty,
                        warehouseCode = item.LocationId ?? 0
                    });
                }

                responseList.Add(docResponse);
            }

            return responseList;
        }
        public async Task ClearByTransactionAsync(int transactionId)
        {
            var tx = await _stockTransactionService.GetTransactionById(transactionId)
                     ?? throw new KeyNotFoundException($"Không tìm thấy Transaction {transactionId}");

            tx.ActualQty = 0;
            tx.Status = StockTransactionStatus.Draft.ToString();
            await _stockTransactionService.UpdateStockTransaction(tx);

            var adjItem = await _adjustmentItemService.GetByAdjustmentAndProduct(
                tx.Document.ReferenceId.Value, tx.ProductId.Value);

            if (adjItem != null)
            {
                adjItem.CountedQty = null;
                adjItem.DifferenceQty = null;
                await _adjustmentItemService.UpdateCount(adjItem.Id, 0);
            }
        }
        public async Task ClearAllDraftAdjustmentsAsync()
        {
            var adjustments = await _adjustmentService.GetAllAdjustment();

            var draftAdjustments = adjustments.Where(a => a.Status == "Draft").ToList();

            foreach (var adj in draftAdjustments)
            {
                var adjItems = await _adjustmentItemService.GetItemsByAdjustmentId(adj.Id);

                foreach (var item in adjItems)
                {
                    item.CountedQty = null;
                    item.DifferenceQty = null;
                    await _adjustmentItemService.UpdateCount(item.Id, 0);

                    var tx = await _stockTransactionService.GetByProductLocationLot(
                        item.ProductId ?? 0, item.LocationId ?? 0, item.LotId);

                    if (tx != null)
                    {
                        tx.ActualQty = 0;
                        tx.Status = StockTransactionStatus.Draft.ToString();
                        await _stockTransactionService.UpdateStockTransaction(tx);
                    }
                }
            }
        }

    }
}