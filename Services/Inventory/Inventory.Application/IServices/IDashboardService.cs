using Inventory.Application.DTOs.Dashboard;
using System;
using System.Threading.Tasks;

namespace Inventory.Application.IServices
{
    public interface IDashboardService
    {
        Task<DashboardTrendResponseDto> GetInventoryTrendAsync(DateTime startDate, DateTime endDate, IEnumerable<int>? warehouseIds = null);
    }
}
