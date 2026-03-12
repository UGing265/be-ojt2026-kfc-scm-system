using Inventory.Domain.Entities;

namespace Inventory.Application.IServices
{
    public interface ICurrentInventoryService
    {
        Task<CurrentInventory?> GetCurrentInventoryById(int id);
        Task UpdateQuantity(int id, decimal newQuantity);
        Task<IEnumerable<CurrentInventory>> GetByLocationAsync(int locationId);

        Task<CurrentInventory?> GetCurrentInventoryByLotIdAndProductId(int productId, int lotId);
     Task<CurrentInventory> CreateCurrentInventory(CurrentInventory currentInventory);
        Task UpdateCurrentInventory(CurrentInventory inventory);
    }
}
