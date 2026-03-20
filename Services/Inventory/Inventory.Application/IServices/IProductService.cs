using Inventory.Application.DTOs;

namespace Inventory.Application.IServices;

public interface IProductService
{
    Task<PagedResultDto<ProductDto>> GetAllAsync(
        string? search = null,
        bool? isActive = true,
        int? categoryId = null,
        int page = 1,
        int pageSize = 5);
    Task<ProductDto> GetByIdAsync(int id);
    Task<ProductDto> GetByCodeAsync(string code);
    Task CreateAsync(CreateProductDto dto);
    Task UpdateAsync(int id, UpdateProductDto dto);
    Task SoftDeleteAsync(int id);
    Task RestoreAsync(int id);
}
