using Inventory.Application.DTOs.PurchaseOrder;
using Inventory.Application.IRepositories;
using Inventory.Domain.Common.Constants;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace Inventory.Infrastructure.Repositories
{
    public class PurchaseOrderRepository : IPurchaseOrderRepository
    {
        private readonly InventoryDbContext _context;

        public PurchaseOrderRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PurchaseOrder>> GetAllAsync()
        {
            return await _context.PurchaseOrders
                .Include(p => p.PurchaseOrderItems)
                .ToListAsync();
        }

        public async Task<PurchaseOrder?> GetByIdAsync(int id)
        {
            return await _context.PurchaseOrders
                .Include(p => p.PurchaseOrderItems)
                .SingleOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<PurchaseOrder>> GetBySupplierIdAsync(int supplierId)
        {
            return await _context.PurchaseOrders
                .Where(p => p.SupplierId == supplierId)
                .ToListAsync();
        }

        public async Task<List<PurchaseOrder>> GetByStatusAsync(string status)
        {
            return await _context.PurchaseOrders
                .Where(p => p.Status == status)
                .ToListAsync();
        }

        public async Task<List<PurchaseOrder>> GetByCreatedAtAsync(DateTime createdAt)
        {
            return await _context.PurchaseOrders
                .Where(p => p.CreatedAt.HasValue && p.CreatedAt.Value.Date == createdAt.Date)
                .ToListAsync();
        }

        public async Task<List<PurchaseOrder>> GetByConfirmedAtAsync(DateTime confirmedAt)
        {
            return await _context.PurchaseOrders
                .Where(p => p.ConfirmedAt.HasValue && p.ConfirmedAt.Value.Date == confirmedAt.Date)
                .ToListAsync();
        }

        public async Task<List<PurchaseOrder>> GetByCompletedAtAsync(DateTime completedAt)
        {
            return await _context.PurchaseOrders
                .Where(p => p.CompletedAt.HasValue && p.CompletedAt.Value.Date == completedAt.Date)
                .ToListAsync();
        }

        public async Task UpdateSupplierAsync(int id, int supplierId)
        {
            var order = await GetByIdAsync(id);
            if (order == null)
                throw new Exception($"PurchaseOrder with id {id} not found.");

            order.SupplierId = supplierId;
            _context.PurchaseOrders.Update(order);
        }

        public async Task UpdateStatusAsync(int id, string status)
        {
            var order = await GetByIdAsync(id);
            if (order == null)
                throw new Exception($"PurchaseOrder with id {id} not found.");

            order.Status = status;
            var now = DateTime.UtcNow;

            if (status == PurchaseOrderStatus.Confirmed.ToString())
                order.ConfirmedAt = now;
            else if (status == PurchaseOrderStatus.Completed.ToString())
                order.CompletedAt = now;

            _context.PurchaseOrders.Update(order);
        }
        public async Task AddAsync(CreatePurchaseOrderDto order)
        {
            string status = (order.ReceivedQty == order.OrderedQty)?PurchaseOrderStatus.Pending.ToString(): PurchaseOrderStatus.PartiallyReceived.ToString();

            var newOrder = new PurchaseOrder
            {
                SupplierId = order.SupplierId,
                Status = status,
                CreatedAt = DateTime.UtcNow,
                PurchaseOrderItems = new List<PurchaseOrderItem>
                {
                    new PurchaseOrderItem
                    {
                        ProductId = order.ProductId,
                        OrderedQty = order.OrderedQty,
                        ReceivedQty = order.ReceivedQty,
                        UnitPrice = order.UnitPrice,
                        Subtotal = order.UnitPrice * order.OrderedQty
                    }
                }
            };

            await _context.PurchaseOrders.AddAsync(newOrder);
        }
        public async Task<PurchaseOrder> CreatePurchaseOrder(PurchaseOrder order)
        {
            await _context.PurchaseOrders.AddAsync(order);
            return order;
        }
        public async Task UpdatePurchaseOrder(PurchaseOrder po)
        {
            _context.PurchaseOrders.Update(po);
            await Task.CompletedTask;
        }

    }
}
