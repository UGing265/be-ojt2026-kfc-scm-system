using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories;

public interface IInventoryAdjustmentRepository
{
    Task<IEnumerable<InventoryAdjustment>> GetAllAsync();
}
