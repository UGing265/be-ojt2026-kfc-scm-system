using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories
{
    public interface ICurrentInventoryRepository
    {
        Task<IEnumerable<CurrentInventory>> GetAllAsync();
        Task<CurrentInventory?> GetCurrentInventoryById(int id);
        Task UpdateQuantityCurrentInventory(int id, decimal quantity);
        Task<IEnumerable<CurrentInventory>> GetByLocationAsync(int locationId);
        Task<CurrentInventory?> GetCurrentInventoryByLotIdAndProductId(int productId, int lotId);
        Task<CurrentInventory> CreateCurrentInventory(CurrentInventory currentInventory);
        Task UpdateCurrentInventory(CurrentInventory inventory);
    }
}
