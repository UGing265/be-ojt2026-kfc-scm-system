using Inventory.Application.DTOs;

namespace Inventory.Application.IServices;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllAsync();
}
