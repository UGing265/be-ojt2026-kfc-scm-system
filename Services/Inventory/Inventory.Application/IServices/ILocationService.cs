using Inventory.Application.DTOs;
using Inventory.Application.DTOs.Common;
using Inventory.Domain.Entities;

namespace Inventory.Application.IServices
{
    public interface ILocationService
    {
        Task CreateDefaultLocations(Warehouse warehouse);

        Task<LocationDto> CreateAsync(CreateLocationDto dto);

        Task<IEnumerable<LocationDto>> GetAllAsync();

        Task<IEnumerable<LocationDto>> GetByWarehouseIdAsync(int warehouseId);

        Task<PagedResponse<LocationDto>> GetPaginatedAsync(int pageIndex, int pageSize, int? warehouseId = null, bool? isActive = null);

        Task<IEnumerable<LocationDto>> GetActivesAsync();

        Task<IEnumerable<LocationDto>> GetInactivesAsync();

        Task<LocationDto?> GetByIdAsync(int id);

        Task<LocationDto> UpdateAsync(int id, LocationDto dto);

        Task DeactivateAsync(int id);

        Task ActivateAsync(int id);

        Task DeleteAsync(int id);
    }
}
