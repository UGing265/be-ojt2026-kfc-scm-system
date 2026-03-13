using Inventory.Application.DTOs;
using Inventory.Application.IServices;
using Inventory.Application.Services;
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

        public InventoryVoucherService(
            ICurrentInventoryService currentInventoryService,
            IInventoryAdjustmentService adjustmentService,
            IInventoryAdjustmentItemService adjustmentItemService,
            IStockDocumentService stockDocumentService,
            IStockTransactionService stockTransactionService,
            IProductService productService)
        {
            _currentInventoryService = currentInventoryService;
            _adjustmentService = adjustmentService;
            _adjustmentItemService = adjustmentItemService;
            _stockDocumentService = stockDocumentService;
            _stockTransactionService = stockTransactionService;
            _productService = productService;
        }

        public async Task<StockTransaction> CreateInventoryVoucher(int currentInventoryId)
        {
            var adjustment = await _adjustmentService.CreateAdjustment();

            var currentInventory = await _currentInventoryService.GetCurrentInventoryById(currentInventoryId);
            if (currentInventory == null || !currentInventory.ProductId.HasValue || !currentInventory.LocationId.HasValue)
                throw new InvalidOperationException("Invalid inventory or missing product/location");

            var commonLocationId = currentInventory.LocationId.Value;

            var stockDocDto = new CreateStockDocumentDto
            {
                FromLocationId = commonLocationId,
                ToLocationId = commonLocationId,
                ReferenceId = adjustment.Id,
            };
            var stockDoc = await _stockDocumentService.CreateStockDocument(stockDocDto);

            var adjItem = new InventoryAdjustmentItem
            {
                AdjustmentId = adjustment.Id,
                ProductId = currentInventory.ProductId.Value,
                LocationId = commonLocationId,
                LotId = currentInventory.LotId,
                SystemQty = currentInventory.Quantity,
            };
            await _adjustmentItemService.CreateAdjustmentItem(adjItem);

            var product = await _productService.GetByIdAsync(currentInventory.ProductId.Value);

            var stockTran = new StockTransaction
            {
                DocumentId = stockDoc.Id,
                ProductId = adjItem.ProductId,
                UomId = product.BaseUomId,
                FromLocationId = commonLocationId,
                ToLocationId = commonLocationId,
                PlannedQty = adjItem.SystemQty ?? 0,
                ActualQty = adjItem.CountedQty ?? 0,
                ReservedQty = currentInventory.ReservedQuantity ?? 0,
                LotId = adjItem.LotId,
                TransactionType = StockTransactionType.Adjustment.ToString(),
                Status = StockTransactionStatus.Pending.ToString(),
                CreatedAt = DateTime.UtcNow,
            };

            var savedTran = await _stockTransactionService.CreateStockTransaction(stockTran);
            return savedTran;
        }




        public async Task<StockTransaction> CompleteInventoryVoucher(int transactionId, decimal countedQty, string origin)
        {
            var transaction = await _stockTransactionService.GetTransactionById(transactionId);
            if (transaction == null)
                throw new KeyNotFoundException($"Transaction {transactionId} not found");

            if (!transaction.DocumentId.HasValue)
                throw new InvalidOperationException("Transaction DocumentId cannot be null");

            var stockDoc = await _stockDocumentService.GetStockDocumentById(transaction.DocumentId.Value);
            if (stockDoc == null || !stockDoc.ReferenceId.HasValue)
                throw new KeyNotFoundException("StockDocument not found or missing ReferenceId");

            if (!transaction.ProductId.HasValue)
                throw new InvalidOperationException("Transaction ProductId cannot be null");

            var adjItem = await _adjustmentItemService.GetByAdjustmentAndProduct(stockDoc.ReferenceId.Value, transaction.ProductId.Value);
            if (adjItem == null || !adjItem.ProductId.HasValue)
                throw new KeyNotFoundException("Adjustment item not found or invalid");

            await _adjustmentItemService.UpdateCount(adjItem.Id, countedQty);
            await _currentInventoryService.UpdateQuantity(adjItem.ProductId.Value, countedQty);
            await _stockTransactionService.CompleteStockTransaction(transaction.Id, countedQty);
            await _stockDocumentService.CompleteStockDocument(stockDoc.Id, origin);

            await _adjustmentService.CompleteAdjustment(stockDoc.ReferenceId.Value);



            return transaction; 
        }

    }
}      