using Inventory.Application.DTOs;
using Inventory.Domain.Entities;

namespace Inventory.Application.IServices
{
    public interface ILocationService
    {
        Task CreateDefaultLocations(Warehouse warehouse);

        Task<LocationDto> CreateAsync(CreateLocationDto dto);

        Task<IEnumerable<LocationDto>> GetAllAsync();

        Task<IEnumerable<LocationDto>> GetByWarehouseIdAsync(int warehouseId);

        Task<PagedResultDto<LocationDto>> GetPaginatedAsync(int page, int pageSize, int? warehouseId = null, bool? isActive = null, string? search = null);

        Task<IEnumerable<LocationDto>> GetActivesAsync();

        Task<IEnumerable<LocationDto>> GetInactivesAsync();

        Task<LocationDto?> GetByIdAsync(int id);

        Task<LocationDto> UpdateAsync(int id, LocationDto dto);

        Task DeactivateAsync(int id);

        Task ActivateAsync(int id);

        Task DeleteAsync(int id);
    }
}
