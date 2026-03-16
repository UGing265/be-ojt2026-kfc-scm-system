using Inventory.Application.DTOs;
using Inventory.Application.DTOs.PurchaseOrder;
using Inventory.Application.IServices;
using Inventory.Domain.Common.Constants;
using Inventory.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace Inventory.Application.Services
{
    public class PurchaseOrderOrchestrate : IPurchaseOrderOrchestrate
    {
        private readonly IPurchaseOrderService _purchaseOrderService;
        private readonly IStockDocumentService _stockDocumentService;
        private readonly IPurchaseOrderItemService _purchaseOrderItemService;
        private readonly IStockTransactionService _stockTransactionService;
        private readonly ICurrentInventoryService _currentInventoryService;
        private readonly IProductService _productService;
        private readonly ISupplierService _supplierService;
        private readonly IProductLotService _lotService;

        public PurchaseOrderOrchestrate(
            IPurchaseOrderService purchaseOrderService,
            IStockDocumentService stockDocumentService,
            IPurchaseOrderItemService purchaseOrderItemService,
            IStockTransactionService stockTransactionService,
            ICurrentInventoryService currentInventoryService,
            IProductService productService,
            ISupplierService supplierService,
            IProductLotService lotService)
        {
            _purchaseOrderService = purchaseOrderService;
            _stockDocumentService = stockDocumentService;
            _purchaseOrderItemService = purchaseOrderItemService;
            _stockTransactionService = stockTransactionService;
            _currentInventoryService = currentInventoryService;
            _productService = productService;
            _supplierService = supplierService;
            _lotService = lotService;
        }

        public async Task<int> CreateDraftPurchaseOrderAsync(CreateDraftPurchaseOrderInputDto input)
        {
            if (input.ToLocationId == null || input.ToLocationId == 0)
                throw new ArgumentException("ToLocationId is required and cannot be null or zero");

            var existingDoc = await _stockDocumentService.GetStockDocumentByPoNo(input.PoNo);
            PurchaseOrder po;
            StockDocument doc;

            if (existingDoc != null)
            {
                po = await _purchaseOrderService.GetByIdAsync(existingDoc.ReferenceId.Value);
                doc = existingDoc;
            }
            else
            {
                //nguyen dong var nay

                var supplier = await _supplierService.GetSupplierByIdAsync(input.SupplierId);
                if (supplier == null)
                {
                    //supplier = await _supplierService.CreateSupplierAsync(new Supplier
                    //{
                    //    Name = "New Supplier",
                    //    CreatedAt = DateTime.UtcNow
                    //});
                }

                po = await _purchaseOrderService.CreatePurchaseOrder(new PurchaseOrder
                {
                    SupplierId = supplier.Id,
                    Status = PurchaseOrderStatus.Draft.ToString(),
                    CreatedAt = DateTime.UtcNow,
                    ConfirmedAt = null,
                    CompletedAt = null,
                    ToLocationId = input.ToLocationId   
                });

                var countPo = (await _stockDocumentService.GetAllAsync()).Count();
                var docNo = $"PO-{DateTime.UtcNow.Year}-{countPo + 1:D3}";

                doc = await _stockDocumentService.CreateStockDocumentPurchase(new StockDocument
                {
                    DocumentNo = docNo,
                    DocumentType = StockDocumentType.PurchaseOrder.ToString(),
                    ReferenceType = StockDocumentReferenceType.PurchaseOrder.ToString(),
                    ReferenceId = po.Id,
                    FromLocationId = supplier.Id,
                    ToLocationId = input.ToLocationId,
                    Status = StockDocumentStatus.Draft.ToString(),
                    CreatedAt = null,
                    CompletedAt = null
                });
            }

            foreach (var item in input.Items)
            {
                var lot = await _lotService.GetByIdAsync(item.LotId);
                if (lot == null)
                {
                    if (string.IsNullOrWhiteSpace(item.LotName))
                        throw new ArgumentException($"Lot {item.LotId} not found and LotName is required to create new lot");

                    if (item.ExpirationDate == default)
                        throw new ArgumentException("ExpirationDate is required when creating new lot");

                    var newLot = await _lotService.CreateProductLot(new ProductLot
                    {
                        ProductId = item.ProductId,
                        LotNumber = item.LotName,
                        ExpirationDate = item.ExpirationDate,
                    });

                    item.LotId = newLot.Id;
                }

                var product = await _productService.GetByIdAsync(item.ProductId);
                if (product == null) throw new ArgumentException($"Product {item.ProductId} not found");

                var existingItem = await _purchaseOrderItemService.GetByPurchaseOrderIdAndProductId(po.Id, item.ProductId);

                if (existingItem != null)
                {
                    existingItem.OrderedQty = item.Quantity;
                    existingItem.Subtotal = existingItem.UnitPrice * existingItem.OrderedQty;
                    await _purchaseOrderItemService.UpdatePurchaseOrderItem(existingItem);
                }
                else
                {
                    await _purchaseOrderItemService.CreatePurchaseOrderItem(new PurchaseOrderItem
                    {
                        PurchaseOrderId = po.Id,
                        ProductId = item.ProductId,
                        OrderedQty = item.Quantity,
                        ReceivedQty = null,
                        UnitPrice = product.StockPrice,
                        Subtotal = product.StockPrice * item.Quantity
                    });
                }

                var inventory = await _currentInventoryService.GetCurrentInventoryByLotIdAndProductIdAndLocationId(item.ProductId, item.LotId,(int) input.ToLocationId);
                var reservedQty = inventory?.ReservedQuantity ?? 0;

                await _stockTransactionService.CreateStockTransactionPurchase(new StockTransaction
                {
                    DocumentId = doc.Id,
                    ProductId = item.ProductId,
                    LotId = item.LotId,
                    PlannedQty = item.Quantity,
                    ActualQty = null,
                    UomId = product.BaseUomId,
                    FromLocationId = input.SupplierId,
                    ToLocationId = input.ToLocationId,
                    ReservedQty = reservedQty,
                    TransactionType = StockTransactionType.Receipt.ToString(),
                    Status = StockTransactionStatus.Draft.ToString(),
                    PlannedDate = input.PlannedDate,
                    CreatedAt = null,
                    CompletedAt = null
                });
            }

            return po.Id;
        }
         public async Task<int> ConfirmPurchaseOrderAsync(CreateConfirmPurchaseOrderInputDto input)
             {
            if (input.ToLocationId == null || input.ToLocationId == 0)
                throw new ArgumentException("ToLocationId is required and cannot be null or zero");

            var existingDoc = await _stockDocumentService.GetStockDocumentByPoNo(input.PoNo);
            PurchaseOrder po;
            StockDocument doc;

            if (existingDoc != null)
            {
                po = await _purchaseOrderService.GetByIdAsync(existingDoc.ReferenceId.Value);
                doc = existingDoc;

                po.SupplierId = input.SupplierId;
                po.ToLocationId = input.ToLocationId;
                po.Status = PurchaseOrderStatus.Confirmed.ToString();
                po.ConfirmedAt = DateTime.UtcNow;
                await _purchaseOrderService.UpdatePurchaseOrder(po);

                doc.FromLocationId = input.SupplierId;
                doc.Status = StockDocumentStatus.Confirmed.ToString();
                doc.ToLocationId = input.ToLocationId;
                doc.CreatedAt = DateTime.UtcNow;
                await _stockDocumentService.UpdateStockDocument(doc);
            }
            else
            {
                //nguyen dong var nay

                var supplier = await _supplierService.GetSupplierByIdAsync(input.SupplierId);
                if (supplier == null)
                {
                    //supplier = await _supplierService.CreateSupplier(new Supplier
                    //{
                    //    Name = "New Supplier",
                    //    CreatedAt = DateTime.UtcNow
                    //});
                }

                po = await _purchaseOrderService.CreatePurchaseOrder(new PurchaseOrder
                {
                    SupplierId = supplier.Id,
                    Status = PurchaseOrderStatus.Confirmed.ToString(),
                    ToLocationId = input.ToLocationId,
                    CreatedAt = DateTime.UtcNow,
                    ConfirmedAt = DateTime.UtcNow,
                    CompletedAt = null
                });

                var countPo = (await _stockDocumentService.GetAllAsync()).Count();
                var docNo = $"PO-{DateTime.UtcNow.Year}-{countPo + 1:D3}";

                doc = await _stockDocumentService.CreateStockDocumentPurchase(new StockDocument
                {
                    DocumentNo = docNo,
                    DocumentType = StockDocumentType.PurchaseOrder.ToString(),
                    ReferenceType = StockDocumentReferenceType.PurchaseOrder.ToString(),
                    ReferenceId = po.Id,
                    FromLocationId = supplier.Id,
                    ToLocationId = input.ToLocationId,
                    Status = StockDocumentStatus.Confirmed.ToString(),
                    CreatedAt = DateTime.UtcNow,
                    CompletedAt = null
                });
            }

            foreach (var item in input.Items)
            {
                var lot = await _lotService.GetByIdAsync(item.LotId);
                if (lot == null)
                {
                    if (string.IsNullOrWhiteSpace(item.LotName))
                        throw new ArgumentException($"Lot {item.LotId} not found and LotName is required to create new lot");

                    if (item.ExpirationDate == default)
                        throw new ArgumentException("ExpirationDate is required when creating new lot");

                    var newLot = await _lotService.CreateProductLot(new ProductLot
                    {
                        ProductId = item.ProductId,
                        LotNumber = item.LotName,
                        ExpirationDate = item.ExpirationDate,
                    });

                    item.LotId = newLot.Id;
                }


                var product = await _productService.GetByIdAsync(item.ProductId);
                if (product == null) throw new ArgumentException($"Product {item.ProductId} not found");

                var existingItem = await _purchaseOrderItemService.GetByPurchaseOrderIdAndProductId(po.Id, item.ProductId);

                if (existingItem != null)
                {
                    existingItem.OrderedQty = item.Quantity;
                    existingItem.ReceivedQty = item.RealQuantity;
                    existingItem.Subtotal = existingItem.UnitPrice * existingItem.OrderedQty;
                    await _purchaseOrderItemService.UpdatePurchaseOrderItem(existingItem);
                }
                else
                {
                    await _purchaseOrderItemService.CreatePurchaseOrderItem(new PurchaseOrderItem
                    {
                        PurchaseOrderId = po.Id,
                        ProductId = item.ProductId,
                        OrderedQty = item.Quantity,
                        ReceivedQty = item.RealQuantity,
                        UnitPrice = product.StockPrice,
                        Subtotal = product.StockPrice * item.Quantity
                    });
                }

                var inventory = await _currentInventoryService.GetCurrentInventoryByLotIdAndProductIdAndLocationId(item.ProductId, item.LotId,(int) input.ToLocationId);
                var reservedQty = inventory?.ReservedQuantity ?? 0;

                await _stockTransactionService.CreateStockTransactionPurchase(new StockTransaction
                {
                    DocumentId = doc.Id,
                    ProductId = item.ProductId,
                    LotId = item.LotId,
                    PlannedQty = item.Quantity,
                    ActualQty = item.RealQuantity,
                    UomId = product.BaseUomId,
                    FromLocationId = input.SupplierId,
                    ToLocationId = input.ToLocationId,
                    ReservedQty = reservedQty,
                    TransactionType = StockTransactionType.Receipt.ToString(),
                    Status = StockTransactionStatus.Confirmed.ToString(),
                    PlannedDate = input.PlannedDate,
                    CreatedAt = DateTime.UtcNow,
                    CompletedAt = null
                });
            }

            return po.Id;
        }
        public async Task<int> CompletePurchaseOrderAsync(string poNo)
        {
            var doc = await _stockDocumentService.GetStockDocumentByPoNo(poNo);
            if (doc == null) throw new ArgumentException($"Document with PoNo {poNo} not found");

            var po = await _purchaseOrderService.GetByIdAsync(doc.ReferenceId.Value);

            po.Status = PurchaseOrderStatus.Completed.ToString();
            po.CompletedAt = DateTime.UtcNow;
            await _purchaseOrderService.UpdatePurchaseOrder(po);

            doc.Status = StockDocumentStatus.Completed.ToString();
            doc.CompletedAt = DateTime.UtcNow;
            await _stockDocumentService.UpdateStockDocument(doc);

            var transactions = await _stockTransactionService.GetByDocumentId(doc.Id);
            foreach (var tran in transactions)
            {
                tran.Status = StockTransactionStatus.Completed.ToString();
                tran.CompletedAt = DateTime.UtcNow;
                await _stockTransactionService.UpdateStockTransaction(tran);

                var inventory = await _currentInventoryService
                .GetCurrentInventoryByLotIdAndProductIdAndLocationId((int)tran.ProductId, (int)tran.LotId, (int)tran.ToLocationId);

                if (inventory == null)
                {
                    await _currentInventoryService.CreateCurrentInventory(new CurrentInventory
                    {
                        ProductId = tran.ProductId,
                        LotId = tran.LotId,
                        Quantity = tran.ActualQty ?? 0,
                        LocationId = tran.ToLocationId, 
                        ReservedQuantity = 0,
                    });
                }
                else
                {
                    inventory.Quantity += tran.ActualQty ?? 0;
                    await _currentInventoryService.UpdateCurrentInventory(inventory);
                }

            }

            return po.Id;
        }

    }
}
