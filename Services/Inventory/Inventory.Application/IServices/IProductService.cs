using Inventory.Application.DTOs;

namespace Inventory.Application.IServices;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllAsync();
    Task<IEnumerable<ProductDto>> GetArchivedAsync();
    Task<ProductDto> GetByIdAsync(int id);
    Task<ProductDto> GetByCodeAsync(string code);
    Task CreateAsync(CreateProductDto dto);
    Task UpdateAsync(int id, UpdateProductDto dto);
    Task SoftDeleteAsync(int id);
    Task RestoreAsync(int id);
}
