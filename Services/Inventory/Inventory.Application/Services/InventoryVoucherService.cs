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
       List<int> currentInventoryIds, int? managerId, int? userId)
        {
            if (currentInventoryIds == null || !currentInventoryIds.Any())
                throw new ArgumentException("Danh sách kiểm kê không được rỗng");

            if (!managerId.HasValue && (!userId.HasValue || userId.Value <= 0))
                throw new ArgumentException("Phải có managerId hoặc userId hợp lệ");

            Warehouse? warehouse = managerId.HasValue
                ? await _warehouse.GetWarehouseByManagerIdAsync(managerId.Value)
                : await _warehouse.GetWarehouseByManagerIdAsync(userId.Value);

            if (warehouse == null)
                throw new KeyNotFoundException("Không tìm thấy kho cho user/manager");

            var locations = await _locationService.GetLocationByWarehouseIdAsync(warehouse.Id);
            if (locations == null || !locations.Any())
                throw new InvalidOperationException($"Kho {warehouse.Id} không có vị trí nào");
            
            var inventories = await _currentInventoryService.GetCurrentInventoryByIds(currentInventoryIds);
            if (inventories == null || !inventories.Any())
                throw new KeyNotFoundException("Không tìm thấy dữ liệu kiểm kê");
            var locationIds = locations.Select(l => l.Id).ToHashSet();

            if (inventories.Any(inv => !locationIds.Contains(inv.LocationId ?? 0)))
            {
                throw new InvalidOperationException("Danh sách kiểm kê phải thuộc cùng một warehouse");
            }
            foreach (var inv in inventories)
            {
                if (!inv.ProductId.HasValue || !inv.LocationId.HasValue)
                    throw new InvalidOperationException($"Inventory {inv.Id} thiếu ProductId hoặc LocationId");

                if (!locations.Any(l => l.Id == inv.LocationId))
                    throw new InvalidOperationException($"Inventory {inv.Id} không thuộc kho {warehouse.Id}");

                if (inv.Quantity < 0 || (inv.ReservedQuantity.HasValue && inv.ReservedQuantity.Value < 0))
                    throw new InvalidOperationException($"Inventory {inv.Id} có số lượng không hợp lệ");
            }

            var adjustment = await _adjustmentService.CreateAdjustment()
                             ?? throw new InvalidOperationException("Không thể tạo phiếu kiểm kê");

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

            foreach (var inv in inventories)
            {
                var adjItem = new InventoryAdjustmentItem
                {
                    AdjustmentId = adjustment.Id,
                    ProductId = inv.ProductId.Value,
                    LocationId = inv.LocationId.Value,
                    LotId = inv.LotId,
                    SystemQty = inv.Quantity,
                    CountedQty = 0,
                    DifferenceQty = 0,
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
                    Status = StockTransactionStatus.Pending.ToString(),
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
                    Different = adjItem.DifferenceQty ?? 0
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

            Warehouse? warehouse = managerId.HasValue
                ? await _warehouse.GetWarehouseByManagerIdAsync(managerId.Value)
                : await _warehouse.GetWarehouseByManagerIdAsync(userId.Value);

            if (warehouse == null)
                throw new KeyNotFoundException("Không tìm thấy kho cho user/manager");

            var locations = await _locationService.GetLocationByWarehouseIdAsync(warehouse.Id);
            if (locations == null || !locations.Any())
                throw new InvalidOperationException($"Kho {warehouse.Id} không có vị trí nào");
            var inventoryIds = request.CompleteAdjustmentLists.Select(x => x.InventoryId).ToList();
            var inventories = await _currentInventoryService.GetCurrentInventoryByIds(inventoryIds);
            if (inventories == null || !inventories.Any())
                throw new KeyNotFoundException("Không tìm thấy dữ liệu kiểm kê");

            if (inventories == null || !inventories.Any())
                throw new KeyNotFoundException("Không tìm thấy dữ liệu kiểm kê");

            var locationIds = locations.Select(l => l.Id).ToHashSet();
            if (inventories.Any(inv => !locationIds.Contains(inv.LocationId ?? 0)))
                throw new InvalidOperationException("Danh sách kiểm kê phải thuộc cùng một warehouse");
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
                 tx.ProductId.Value,
                 tx.LotId ?? 0,
                 tx.FromLocationId.Value
                );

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
                    CreatedAt = tx.CreatedAt.Value,
                    CompletedAt = tx.CompletedAt.Value
                });

            }

            return responseList;
        }


    }
}