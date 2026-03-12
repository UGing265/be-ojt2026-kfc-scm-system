using Inventory.Domain.Entities;

namespace Inventory.Application.IServices
{
    public interface IProductLotService
    {

        Task<ProductLot?> GetProductLotByLotIdAndProductId(int productId, int lotId);
        Task<ProductLot?> GetByIdAsync(int id);

        Task<ProductLot> CreateProductLot(ProductLot productLot);
           
        

    }
}
