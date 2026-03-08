using Inventory.Application.DTOs;
using Inventory.Application.DTOs.Common;
using Inventory.Domain.Entities;

namespace Inventory.Application.IServices;

public interface IWarehouseService
{
    Task<IEnumerable<WarehouseDto>> GetAllAsync();

    Task<PagedResponse<WarehouseDto>> GetPaginatedAsync(int pageIndex, int pageSize, bool? isActive = null);

    Task<IEnumerable<WarehouseDto>> GetActivesAsync();

    Task<IEnumerable<WarehouseDto>> GetInactivesAsync();

    Task<WarehouseDto?> GetByIdAsync(int id);

    Task<WarehouseDto> UpdateAsync(int id, CreateWarehouseDto dto);

    Task DeactivateAsync(int id);

    Task ActivateAsync(int id);

    Task CreateAsync(CreateWarehouseDto dto);

    Task<WarehouseDto> CreateWithoutDefaultLocationsAsync(CreateWarehouseDto dto);

    Task DeleteAsync(int id);
}
