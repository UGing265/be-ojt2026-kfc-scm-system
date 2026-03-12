using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories;

public interface ICurrentInventoryRepository
{
    Task<IEnumerable<CurrentInventory>> GetAllAsync();
    Task<CurrentInventory?> GetByProductLocationLotAsync(int productId, int locationId, int? lotId);
    Task<List<CurrentInventory>> GetAvailableByProductLocationAsync(int productId, int locationId);
    Task<List<CurrentInventory>> GetAllByProductLocationAsync(int productId, int locationId);
    Task<List<CurrentInventory>> GetReservedByProductLocationAsync(int productId, int locationId);
    Task AddAsync(CurrentInventory currentInventory);
    Task UpdateAsync(CurrentInventory currentInventory);
}
