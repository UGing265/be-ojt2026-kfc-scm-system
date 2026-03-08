using Inventory.Application.DTOs;
using Inventory.Application.DTOs.Common;

namespace Inventory.Application.IServices;

public interface IUomService
{
    Task<IEnumerable<UomDto>> GetAllAsync();

    Task<PagedResponse<UomDto>> GetPaginatedAsync(int pageIndex, int pageSize, string? category = null, bool? isBaseUnit = null);

    Task<UomDto?> GetByIdAsync(int id);

    Task<IEnumerable<UomDto>> GetByCategoryAsync(string category);

    Task<UomDto> CreateBaseUnitAsync(CreateBaseUomDto dto);

    Task<UomDto> CreateAsync(CreateUomDto dto);

    Task<UomDto> UpdateAsync(int id, CreateUomDto dto);

    Task<UomDto> UpdateBaseUnitAsync(int id, UpdateBaseUomDto dto);

    Task DeleteAsync(int id);
}
