using Inventory.Application.DTOs.Dashboard;
using Inventory.Application.DTOs.DashBoard;

namespace Inventory.Application.IServices
{
    public interface IDashBoardService
    {
        Task<List<ParentCategoryGroupDto>> GetProductCountByParentCategoryAsync();
        Task<DashboardTrendResponseDto> GetInventoryTrendAsync(DateTime startDate, DateTime endDate, IEnumerable<int>? warehouseIds = null);
        Task<List<WarehouseInventoryDto>> GetWarehouseInventoryAsync(int? warehouseId = null);
        Task<List<WarehouseInventoryDto>> GetManagerWarehouseInventoryAsync(int warehouseId);
        Task<List<WarehouseInventoryByCategoryDto>> GetWarehouseInventoryByCategoryAsync(int? warehouseId = null);
        Task<List<WarehouseInventoryByCategoryDto>> GetManagerWarehouseInventoryByCategoryAsync(int managerId);
    }
}
