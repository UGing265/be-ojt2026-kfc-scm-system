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
        private readonly IUomService _uomService;

        public PurchaseOrderOrchestrate(
            IPurchaseOrderService purchaseOrderService,
            IStockDocumentService stockDocumentService,
            IPurchaseOrderItemService purchaseOrderItemService,
            IStockTransactionService stockTransactionService,
            ICurrentInventoryService currentInventoryService,
            IProductService productService,
            ISupplierService supplierService,
            IProductLotService lotService,
            IUomService uomService)
        {
            _purchaseOrderService = purchaseOrderService;
            _stockDocumentService = stockDocumentService;
            _purchaseOrderItemService = purchaseOrderItemService;
            _stockTransactionService = stockTransactionService;
            _currentInventoryService = currentInventoryService;
            _productService = productService;
            _supplierService = supplierService;
            _lotService = lotService;
            _uomService = uomService;
        }
      
        public async Task<CreateDraftPurchaseOrderInputDto> CreateDraftPurchaseOrderAsync(CreateDraftPurchaseOrderInputDto input, int managerId)
        {
            if (input.ToLocationId == null || input.ToLocationId == 0)
                throw new ArgumentException("Kho nhận hàng là bắt buộc và không được để trống hoặc bằng 0");

            var existingDoc = await _stockDocumentService.GetStockDocumentByIdAsync(managerId,input.DocId);
            PurchaseOrder po;
            StockDocument doc = new StockDocument
            {
                Id = existingDoc.Id,
                DocumentNo = existingDoc.DocumentNo,
                DocumentType = existingDoc.DocumentType,
                ReferenceType = existingDoc.ReferenceType,
                ReferenceId = existingDoc.ReferenceId,
                Origin = existingDoc.Origin,
                FromLocationId = existingDoc.FromLocationId,
                ToLocationId = existingDoc.ToLocationId,
                Status = existingDoc.Status,
                CreatedAt = existingDoc.CreatedAt,
                CompletedAt = existingDoc.CompletedAt
            };


            if (existingDoc != null)
            {
                po = await _purchaseOrderService.GetByIdAsync(existingDoc.ReferenceId.Value);
               
            }
            else
            {
                var supplier = await _supplierService.GetSupplierById(input.SupplierId);
                if (supplier == null)
                {
                    supplier = await _supplierService.CreateSupplier(new Supplier
                    {
                        Name = "New Supplier",
                        CreatedAt = DateTime.UtcNow
                    });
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
                    Origin = input.origin,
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
                        throw new ArgumentException($"Không tìm thấy lô {item.LotId} và LotName là bắt buộc để tạo mới lô");

                    if (item.ExpirationDate == default)
                        throw new ArgumentException("Ngày hết hạn là bắt buộc khi tạo mới lô");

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
                    UomId = product.PurchaseUomId,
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

            return input;
        }
     
        public async Task<int> CompletePurchaseOrderAsync(string poNo)
        {
            var doc = await _stockDocumentService.GetStockDocumentByPoNo(poNo);
            if (doc == null)
                throw new ArgumentException($"Không tìm thấy chứng từ với số PoNo {poNo}");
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
        
        public async Task<CreateCompletePurchaseOrderInputDto> CompletePurchaseOrderAsync(CreateCompletePurchaseOrderInputDto input, int managerId)
        {
            if (input.ToLocationId == null || input.ToLocationId == 0)
                throw new ArgumentException("Kho nhận hàng là bắt buộc và không được để trống hoặc bằng 0");
            var existingDoc = await _stockDocumentService.GetStockDocumentByIdAsync(managerId,input.DocId);
            PurchaseOrder po;
            StockDocument doc = new StockDocument{
                Id = existingDoc.Id,
                DocumentNo = existingDoc.DocumentNo,
                DocumentType = existingDoc.DocumentType,
                ReferenceType = existingDoc.ReferenceType,
                ReferenceId = existingDoc.ReferenceId,
                Origin = existingDoc.Origin,
                FromLocationId = existingDoc.FromLocationId,
                ToLocationId = existingDoc.ToLocationId,
                Status = existingDoc.Status,
                CreatedAt = existingDoc.CreatedAt,
                CompletedAt = existingDoc.CompletedAt,
            };
        

            if (existingDoc != null)
            {
                po = await _purchaseOrderService.GetByIdAsync(existingDoc.ReferenceId.Value);
                
                if (po.Status != PurchaseOrderStatus.Confirmed.ToString())
                    throw new InvalidOperationException("Chỉ những đơn đã Confirmed mới được Completed");

                po.SupplierId = input.SupplierId;
                po.ToLocationId = input.ToLocationId;               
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
                var supplier = await _supplierService.GetSupplierById(input.SupplierId);
                if (supplier == null)
                {
                    supplier = await _supplierService.CreateSupplier(new Supplier
                    {
                        Name = "New Supplier",
                        CreatedAt = DateTime.UtcNow
                    });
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
                    Origin = input.origin,
                    FromLocationId = supplier.Id,
                    ToLocationId = input.ToLocationId,
                    Status = StockDocumentStatus.Confirmed.ToString(),
                    CreatedAt = DateTime.UtcNow,
                    CompletedAt = null
                });
            }

            foreach (var item in input.Items)
            {
                if (item.RealQuantity <= 0)
                {
                    throw new InvalidOperationException(
                        $"Bạn phải nhập RealQuantity cho sản phẩm {item.ProductId} trước khi xác nhận đơn hàng."
                    );
                }
                var product = await _productService.GetByIdAsync(item.ProductId);
                if (product == null)
                    throw new ArgumentException($"Không tìm thấy sản phẩm với mã {item.ProductId}");
                var transactions = await _stockTransactionService.GetByDocumentId(doc.Id);
                var confirmedTran = transactions.FirstOrDefault(t =>
                    t.ProductId == item.ProductId &&
                    t.LotId == item.LotId &&
                    t.Status == StockTransactionStatus.Confirmed.ToString());

                decimal planRemaining = confirmedTran != null && confirmedTran.PlannedQty.HasValue ? confirmedTran.PlannedQty.Value: item.Quantity;
                var poItem = await _purchaseOrderItemService.GetByPurchaseOrderIdAndProductId(po.Id, item.ProductId);
                if (poItem != null)
                {   
                    if (po.Status == PurchaseOrderStatus.Draft.ToString())
                    {
                        poItem.OrderedQty = item.Quantity;
                        poItem.Subtotal = poItem.UnitPrice * poItem.OrderedQty;
                        await _purchaseOrderItemService.UpdatePurchaseOrderItem(poItem);

                        po.Status = PurchaseOrderStatus.Confirmed.ToString();
                        po.ConfirmedAt = DateTime.UtcNow;
                        await _purchaseOrderService.UpdatePurchaseOrder(po);

                        doc.Status = StockDocumentStatus.Confirmed.ToString();
                        doc.CreatedAt = DateTime.UtcNow;
                        await _stockDocumentService.UpdateStockDocument(doc);
                    }

                    var totalReceived = (poItem.ReceivedQty ?? 0) + item.RealQuantity;
                    if (item.RealQuantity > planRemaining)
                        throw new InvalidOperationException("Số lượng thực tế không được vượt quá số lượng kế hoạch còn lại");

                    if (totalReceived > poItem.OrderedQty)
                        throw new InvalidOperationException("Tổng số lượng đã nhận không được vượt quá số lượng đã đặt");


                    if (poItem.ReceivedQty == null)
                        poItem.ReceivedQty = item.RealQuantity;
                    else
                        poItem.ReceivedQty += item.RealQuantity;

                    poItem.Subtotal = poItem.UnitPrice * poItem.OrderedQty;
                    await _purchaseOrderItemService.UpdatePurchaseOrderItem(poItem);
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


                var inventory = await _currentInventoryService.GetCurrentInventoryByLotIdAndProductIdAndLocationId(
                    item.ProductId, item.LotId, (int)input.ToLocationId);
                var reservedQty = inventory?.ReservedQuantity ?? 0;

                if (item.RealQuantity == planRemaining)
                {
                    if (confirmedTran != null)
                    {
                        confirmedTran.Status = StockTransactionStatus.Completed.ToString();
                        confirmedTran.ActualQty = confirmedTran.PlannedQty;
                        confirmedTran.CompletedAt = DateTime.UtcNow;
                        await _stockTransactionService.UpdateStockTransaction(confirmedTran);
                    }
                    else
                    {
                        await _stockTransactionService.CreateStockTransactionPurchase(new StockTransaction
                        {
                            DocumentId = doc.Id,
                            ProductId = item.ProductId,
                            LotId = item.LotId,
                            PlannedQty = planRemaining,
                            ActualQty = item.RealQuantity,
                            UomId = product.PurchaseUomId,
                            FromLocationId = input.SupplierId,
                            ToLocationId = input.ToLocationId,
                            ReservedQty = reservedQty,
                            TransactionType = StockTransactionType.Receipt.ToString(),
                            Status = StockTransactionStatus.Completed.ToString(),
                            PlannedDate = input.PlannedDate,
                            CreatedAt = DateTime.UtcNow,
                            CompletedAt = DateTime.UtcNow
                        });
                    }

                    if (inventory == null)
                    {
                        await _currentInventoryService.CreateCurrentInventory(new CurrentInventory
                        {
                            ProductId = item.ProductId,
                            LotId = item.LotId,
                            Quantity = item.RealQuantity,
                            LocationId = input.ToLocationId,
                            ReservedQuantity = 0
                        });
                    }
                    else
                    {
                        inventory.Quantity += item.RealQuantity;
                        await _currentInventoryService.UpdateCurrentInventory(inventory);
                    }
                }

            
                else if (item.RealQuantity < planRemaining)
                {
                    if (input.IsSplit)
                    {
                        await _stockTransactionService.CreateStockTransactionPurchase(new StockTransaction
                        {
                            DocumentId = doc.Id,
                            ProductId = item.ProductId,
                            LotId = item.LotId,
                            PlannedQty = item.RealQuantity,
                            ActualQty = item.RealQuantity,
                            UomId = product.PurchaseUomId,
                            FromLocationId = input.SupplierId,
                            ToLocationId = input.ToLocationId,
                            ReservedQty = reservedQty,
                            TransactionType = StockTransactionType.Receipt.ToString(),
                            Status = StockTransactionStatus.Completed.ToString(),
                            PlannedDate = input.PlannedDate,
                            CreatedAt = DateTime.UtcNow,
                            CompletedAt = DateTime.UtcNow
                        });

                        if (inventory == null)
                        {
                            await _currentInventoryService.CreateCurrentInventory(new CurrentInventory
                            {
                                ProductId = item.ProductId,
                                LotId = item.LotId,
                                Quantity = item.RealQuantity,
                                LocationId = input.ToLocationId,
                                ReservedQuantity = 0
                            });
                        }
                        else
                        {
                            inventory.Quantity += item.RealQuantity;
                            await _currentInventoryService.UpdateCurrentInventory(inventory);
                        }

                        var totalReceivedAfterThis = (poItem.ReceivedQty ?? 0) + item.RealQuantity;
                        if (totalReceivedAfterThis >= poItem.OrderedQty)
                        {
                            await _stockTransactionService.CreateStockTransactionPurchase(new StockTransaction
                            {
                                DocumentId = doc.Id,
                                ProductId = item.ProductId,
                                LotId = item.LotId,
                                PlannedQty = planRemaining - item.RealQuantity,
                                ActualQty = 0,
                                UomId = product.PurchaseUomId,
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
                    }
                    else
                    {
                        await _stockTransactionService.CreateStockTransactionPurchase(new StockTransaction
                        {
                            DocumentId = doc.Id,
                            ProductId = item.ProductId,
                            LotId = item.LotId,
                            PlannedQty = planRemaining,
                            ActualQty = item.RealQuantity,
                            UomId = product.PurchaseUomId,
                            FromLocationId = input.SupplierId,
                            ToLocationId = input.ToLocationId,
                            ReservedQty = reservedQty,
                            TransactionType = StockTransactionType.Receipt.ToString(),
                            Status = StockTransactionStatus.Confirmed.ToString(),
                            PlannedDate = input.PlannedDate,
                            CreatedAt = DateTime.UtcNow,
                            CompletedAt = null
                        });
                        var ratio = await _uomService.ValidateUomAsync(product.BaseUomId, product.PurchaseUomId.Value);
                        if (inventory == null)
                        {
                            await _currentInventoryService.CreateCurrentInventory(new CurrentInventory
                            {
                                ProductId = item.ProductId,
                                LotId = item.LotId,
                                Quantity = item.RealQuantity*ratio,
                                LocationId = input.ToLocationId,
                                ReservedQuantity = 0
                            });
                        }
                        else
                        {
                            inventory.Quantity += item.RealQuantity * ratio;
                            await _currentInventoryService.UpdateCurrentInventory(inventory);
                        }
                    }
                }
            }

            var items = await _purchaseOrderItemService.GetPurchaseOrderByOrderId(po.Id);
            bool allCompleted = items.All(i => i.ReceivedQty >= i.OrderedQty);

            if (allCompleted)
            {
                po.Status = PurchaseOrderStatus.Completed.ToString();
                po.CompletedAt = DateTime.UtcNow;

                doc.Status = StockDocumentStatus.Completed.ToString();
                doc.CompletedAt = DateTime.UtcNow;
                await _stockDocumentService.UpdateStockDocument(doc);
            }
            else
            {
                if (input.IsSplit)
                {
                    po.Status = PurchaseOrderStatus.PartiallyReceived.ToString();
                }
                else
                {
                    po.Status = PurchaseOrderStatus.Confirmed.ToString();
                }
            }

            await _purchaseOrderService.UpdatePurchaseOrder(po);
            return input;
        }
        public async Task<CreateCompletePurchaseOrderInputDto> ConfirmPurchaseOrderAsync(CreateCompletePurchaseOrderInputDto input, int managerId)
        {
            if (input.SupplierId <= 0)
                throw new ArgumentException("Nhà cung cấp là bắt buộc và phải lớn hơn 0");

            if (input.ToLocationId <= 0)
                throw new ArgumentException("Kho nhận hàng là bắt buộc và phải lớn hơn 0");

            if (input.SupplierId == input.ToLocationId)
                throw new InvalidOperationException("Nhà cung cấp và kho nhận hàng không được trùng nhau");

            if (input.Items == null || !input.Items.Any())
                throw new ArgumentException("Đơn hàng phải có ít nhất một sản phẩm");

            foreach (var item in input.Items)
            {
                if (item.ProductId <= 0)
                    throw new ArgumentException("Mã sản phẩm phải lớn hơn 0");

                if (item.Quantity <= 0)
                    throw new ArgumentException($"Số lượng đặt cho sản phẩm {item.ProductId} phải lớn hơn 0");

                if (item.RealQuantity <= 0)
                    throw new InvalidOperationException($"Bạn phải nhập số lượng thực tế cho sản phẩm {item.ProductId}");
            }

            var existingDoc = await _stockDocumentService.GetStockDocumentByIdAsync(managerId,input.DocId);
            PurchaseOrder po;
            StockDocument doc = new StockDocument
            {
                Id = existingDoc.Id,
                DocumentNo = existingDoc.DocumentNo,
                DocumentType = existingDoc.DocumentType,
                ReferenceType = existingDoc.ReferenceType,
                ReferenceId = existingDoc.ReferenceId,
                Origin = existingDoc.Origin,
                FromLocationId = existingDoc.FromLocationId,
                ToLocationId = existingDoc.ToLocationId,
                Status = existingDoc.Status,
                CreatedAt = existingDoc.CreatedAt,
                CompletedAt = existingDoc.CompletedAt
            };


            if (existingDoc != null)
            {
                po = await _purchaseOrderService.GetByIdAsync(existingDoc.ReferenceId.Value);
            
            }
            else
            {
                po = await _purchaseOrderService.CreatePurchaseOrder(new PurchaseOrder
                {
                    SupplierId = input.SupplierId,
                    Status = PurchaseOrderStatus.Confirmed.ToString(),
                    ToLocationId = input.ToLocationId,
                    CreatedAt = DateTime.UtcNow,
                    ConfirmedAt = DateTime.UtcNow
                });

                var countPo = (await _stockDocumentService.GetAllAsync()).Count();
                var docNo = $"PO-{DateTime.UtcNow.Year}-{countPo + 1:D3}";

                doc = await _stockDocumentService.CreateStockDocumentPurchase(new StockDocument
                {
                    DocumentNo = docNo,
                    DocumentType = StockDocumentType.PurchaseOrder.ToString(),
                    ReferenceType = StockDocumentReferenceType.PurchaseOrder.ToString(),
                    ReferenceId = po.Id,
                    Origin = input.origin,
                    FromLocationId = input.SupplierId,
                    ToLocationId = input.ToLocationId,
                    Status = StockDocumentStatus.Confirmed.ToString(),
                    CreatedAt = DateTime.UtcNow
                });
            }

            foreach (var item in input.Items)
            {
                var product = await _productService.GetByIdAsync(item.ProductId);
                if (product == null) throw new ArgumentException($"Product {item.ProductId} not found");

                var poItem = await _purchaseOrderItemService.GetByPurchaseOrderIdAndProductId(po.Id, item.ProductId);
                if (poItem == null)
                {
                    poItem = await _purchaseOrderItemService.CreatePurchaseOrderItem(new PurchaseOrderItem
                    {
                        PurchaseOrderId = po.Id,
                        ProductId = item.ProductId,
                        OrderedQty = item.Quantity,
                        ReceivedQty = item.RealQuantity,
                        UnitPrice = product.StockPrice,
                        Subtotal = product.StockPrice * item.Quantity
                    });
                }
                else
                {
                    poItem.ReceivedQty = (poItem.ReceivedQty ?? 0) + item.RealQuantity;
                    poItem.Subtotal = poItem.UnitPrice * poItem.OrderedQty;
                    await _purchaseOrderItemService.UpdatePurchaseOrderItem(poItem);
                }

                await _stockTransactionService.CreateStockTransactionPurchase(new StockTransaction
                {
                    DocumentId = doc.Id,
                    ProductId = item.ProductId,
                    LotId = item.LotId,
                    PlannedQty = item.RealQuantity,
                    ActualQty = item.RealQuantity,
                    UomId = product.PurchaseUomId,
                    FromLocationId = input.SupplierId,
                    ToLocationId = input.ToLocationId,
                    TransactionType = StockTransactionType.Receipt.ToString(),
                    Status = StockTransactionStatus.Confirmed.ToString(),
                    PlannedDate = input.PlannedDate,
                    CreatedAt = DateTime.UtcNow,
                    CompletedAt = DateTime.UtcNow
                });
            }

            po.Status = PurchaseOrderStatus.Confirmed.ToString();
            doc.Status = StockDocumentStatus.Confirmed.ToString();

            await _purchaseOrderService.UpdatePurchaseOrder(po);
            await _stockDocumentService.UpdateStockDocument(doc);

            return input;
        }

    }
}
