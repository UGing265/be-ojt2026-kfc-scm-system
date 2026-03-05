using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories;

public interface ICurrentInventoryRepository
{
    Task<IEnumerable<CurrentInventory>> GetAllAsync();
}
