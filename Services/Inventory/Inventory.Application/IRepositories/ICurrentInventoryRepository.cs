using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories;

public interface ICurrentInventoryRepository
{
    Task<IEnumerable<CurrentInventory>> GetAllAsync();
    Task<CurrentInventory?> GetByProductLocationLotAsync(int productId, int locationId, int? lotId);
    Task AddAsync(CurrentInventory currentInventory);
    Task UpdateAsync(CurrentInventory currentInventory);
}
