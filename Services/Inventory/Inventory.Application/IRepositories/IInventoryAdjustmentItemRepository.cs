using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories;

public interface IInventoryAdjustmentItemRepository
{
    Task<IEnumerable<InventoryAdjustmentItem>> GetAllAsync();
}
