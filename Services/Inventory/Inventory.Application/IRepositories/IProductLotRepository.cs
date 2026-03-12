using Inventory.Domain.Entities;

namespace Inventory.Application.IRepositories;

public interface IProductLotRepository
{
    Task<IEnumerable<ProductLot>> GetAllAsync();
    Task<ProductLot> GetProductLotByLotIdAndProductId(int productId, int lotId);
    Task<ProductLot> CreateProductLot(ProductLot productLot);
    Task<ProductLot?> GetByIdAsync(int id);
}
