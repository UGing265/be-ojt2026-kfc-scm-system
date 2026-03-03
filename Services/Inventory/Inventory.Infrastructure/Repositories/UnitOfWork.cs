
using Microsoft.EntityFrameworkCore;
using Inventory.Application.IRepositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace Inventory.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
<<<<<<< Services/Inventory/Inventory.Infrastructure/Repositories/UnitOfWork.cs
        private readonly InventoryDbContext _inventoryDb;
        private bool _disposed = false; 
        private IDbContextTransaction? _currentTransaction;

        public ICategoryRepository Category { get; }



        public UnitOfWork(InventoryDbContext inventoryDb)
        {
            _inventoryDb = inventoryDb;

            Category = new CategoryRepository(_inventoryDb);
        }
=======

        private readonly InventoryDbContext _context;
        private IDbContextTransaction _currentTransaction;
        private bool _disposed = false;

        public ICategoryRepository Category { get; }
        public ICurrentInventoryRepository CurrentInventory { get; }
        public ICustomerRepository Customer { get; }
        public IInventoryAdjustmentRepository InventoryAdjustment { get; }
        public IInventoryAdjustmentItemRepository InventoryAdjustmentItem { get; }
        public ILocationRepository Location { get; }
        public IProductRepository Product { get; }
        public IProductLotRepository ProductLot { get; }
        public IPurchaseOrderRepository PurchaseOrder { get; }
        public IPurchaseOrderItemRepository PurchaseOrderItem { get; }
        public IReorderingRuleRepository ReorderingRule { get; }
        public ISaleOrderRepository SaleOrder { get; }
        public ISaleOrderItemRepository SaleOrderItem { get; }
        public IStockDocumentRepository StockDocument { get; }
        public IStockTransactionRepository StockTransaction { get; }
        public ISupplierRepository Supplier { get; }
        public ITransferOrderRepository TransferOrder { get; }
        public ITransferOrderItemRepository TransferOrderItem { get; }
        public IUomRepository Uom { get; }


        public UnitOfWork(
            InventoryDbContext context,
            ICategoryRepository category,
            ICurrentInventoryRepository currentInventory,
            ICustomerRepository customer,
            IInventoryAdjustmentRepository inventoryAdjustment,
            IInventoryAdjustmentItemRepository inventoryAdjustmentItem,
            ILocationRepository location,
            IProductRepository product,
            IProductLotRepository productLot,
            IPurchaseOrderRepository purchaseOrder,
            IPurchaseOrderItemRepository purchaseOrderItem,
            IReorderingRuleRepository reorderingRule,
            ISaleOrderRepository saleOrder,
            ISaleOrderItemRepository saleOrderItem,
            IStockDocumentRepository stockDocument,
            IStockTransactionRepository stockTransaction,
            ISupplierRepository supplier,
            ITransferOrderRepository transferOrder,
            ITransferOrderItemRepository transferOrderItem,
            IUomRepository uom)
        {
            _context = context;
            Category = category;
            CurrentInventory = currentInventory;
            Customer = customer;
            InventoryAdjustment = inventoryAdjustment;
            InventoryAdjustmentItem = inventoryAdjustmentItem;
            Location = location;
            Product = product;
            ProductLot = productLot;
            PurchaseOrder = purchaseOrder;
            PurchaseOrderItem = purchaseOrderItem;
            ReorderingRule = reorderingRule;
            SaleOrder = saleOrder;
            SaleOrderItem = saleOrderItem;
            StockDocument = stockDocument;
            StockTransaction = stockTransaction;
            Supplier = supplier;
            TransferOrder = transferOrder;
            TransferOrderItem = transferOrderItem;
            Uom = uom;
        }

>>>>>>> Services/Inventory/Inventory.Infrastructure/Repositories/UnitOfWork.cs
        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_currentTransaction != null)
            {
                throw new InvalidOperationException("A transaction is already in progress.");
            }
<<<<<<< Services/Inventory/Inventory.Infrastructure/Repositories/UnitOfWork.cs
            _currentTransaction = await _inventoryDb.Database.BeginTransactionAsync(cancellationToken);
=======
            _currentTransaction = await _context.Database.BeginTransactionAsync(cancellationToken);
>>>>>>> Services/Inventory/Inventory.Infrastructure/Repositories/UnitOfWork.cs
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            try
            {
<<<<<<< Services/Inventory/Inventory.Infrastructure/Repositories/UnitOfWork.cs
                await _inventoryDb.SaveChangesAsync(cancellationToken);
=======
                await _context.SaveChangesAsync(cancellationToken);
>>>>>>> Services/Inventory/Inventory.Infrastructure/Repositories/UnitOfWork.cs
                await _currentTransaction.CommitAsync(cancellationToken);
            }
            catch
            {
<<<<<<< Services/Inventory/Inventory.Infrastructure/Repositories/UnitOfWork.cs
                await RollbackTransactionAsync(cancellationToken);
                throw;
=======
            await RollbackTransactionAsync(cancellationToken);
            throw;
>>>>>>> Services/Inventory/Inventory.Infrastructure/Repositories/UnitOfWork.cs
            }
            finally
            {
                if (_currentTransaction != null)
                {
                    await _currentTransaction.DisposeAsync();
                    _currentTransaction = null;
                }
            }
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_currentTransaction == null)
            {
                return;
            }
            try
            {
                await _currentTransaction.RollbackAsync(cancellationToken);
            }
            finally
            {
                if (_currentTransaction != null)
                {
                    await _currentTransaction.DisposeAsync();
                    _currentTransaction = null;
                }
            }
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // help save changes in a single transaction
<<<<<<< Services/Inventory/Inventory.Infrastructure/Repositories/UnitOfWork.cs
            return await _inventoryDb.SaveChangesAsync(cancellationToken);
=======
            return await _context.SaveChangesAsync(cancellationToken);
>>>>>>> Services/Inventory/Inventory.Infrastructure/Repositories/UnitOfWork.cs
        }

        // Release unmanaged resources to avoid memory leaks
        protected virtual void Dispose(bool disposing)
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
<<<<<<< Services/Inventory/Inventory.Infrastructure/Repositories/UnitOfWork.cs
=======

>>>>>>> Services/Inventory/Inventory.Infrastructure/Repositories/UnitOfWork.cs
    }
}
