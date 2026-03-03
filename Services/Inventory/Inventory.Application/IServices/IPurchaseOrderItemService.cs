using Inventory.Domain.Entities;

namespace Inventory.Application.IServices;

public interface IPurchaseOrderItemService
{
    Task<IEnumerable<PurchaseOrderItem>> GetAllAsync();
}
