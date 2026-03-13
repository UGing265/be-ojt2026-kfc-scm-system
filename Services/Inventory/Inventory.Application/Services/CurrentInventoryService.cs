using Inventory.Application.IRepositories;
using Inventory.Application.IServices;
using Inventory.Domain.Entities;

namespace Inventory.Application.Services
{
    public class CurrentInventoryService : ICurrentInventoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CurrentInventoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CurrentInventory?> GetCurrentInventoryById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid inventory id");

            return await _unitOfWork.CurrentInventory.GetCurrentInventoryById(id);
        }

        public async Task UpdateQuantity(int id, decimal newQuantity)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid inventory id");

            if (newQuantity < 0)
                throw new ArgumentException("Quantity cannot be negative");

            await _unitOfWork.CurrentInventory.UpdateQuantityCurrentInventory(id, newQuantity);
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task<IEnumerable<CurrentInventory>> GetByLocationAsync(int locationId)
        {
            if (locationId <= 0)
                throw new ArgumentException("Invalid location id");

            return await _unitOfWork.CurrentInventory.GetByLocationAsync(locationId);

        }


        public async Task<CurrentInventory?> GetCurrentInventoryByLotIdAndProductIdAndLocationId(int productId, int lotId, int location)
        {
            if (productId <= 0) throw new ArgumentException("Invalid product id");
            if (lotId <= 0) throw new ArgumentException("Invalid lot id");

            return await _unitOfWork.CurrentInventory.GetCurrentInventoryByLotIdAndProductIdAndLocationId(productId, lotId, location);
        }

        public async Task<CurrentInventory> CreateCurrentInventory(CurrentInventory currentInventory)
        {
            if (currentInventory == null) throw new ArgumentNullException(nameof(currentInventory));
            if (currentInventory.ProductId == null || currentInventory.ProductId <= 0) throw new ArgumentException("Invalid product id");

            await _unitOfWork.CurrentInventory.CreateCurrentInventory(currentInventory);
            await _unitOfWork.SaveChangesAsync();
            return currentInventory;

        }
        public async Task UpdateCurrentInventory(CurrentInventory inventory)
        {
            await _unitOfWork.CurrentInventory.UpdateCurrentInventory(inventory);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}

