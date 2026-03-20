using Inventory.Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Inventory.Presentation.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    [Authorize]
    public class dashBoardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;
        private readonly IWarehouseService _warehouseService;

        public dashBoardController(IDashboardService dashboardService, IWarehouseService warehouseService)
        {
            _dashboardService = dashboardService;
            _warehouseService = warehouseService;
        }

        [HttpGet("trend")]
        public async Task<IActionResult> GetInventoryTrend(
            [FromQuery] DateTime startDate, 
            [FromQuery] DateTime endDate, 
            [FromQuery] int managerId, // Explicitly required as per user request
            [FromQuery] int? warehouseId = null)
        {
            try
            {
                // Get list of warehouses for the provided managerId
                var warehouses = await _warehouseService.GetWarehousesByManagerIdAsync(managerId);
                
                if (warehouses == null || !warehouses.Any())
                    return Ok(new { trend = new List<object>(), pending = new { } });

                List<int> targetWarehouseIds;

                if (warehouseId.HasValue)
                {
                    // If a specific warehouse is requested, check if it belongs to this manager
                    if (!warehouses.Any(w => w.Id == warehouseId.Value))
                        return BadRequest($"Manager {managerId} không quản lý kho có ID {warehouseId}.");
                    
                    targetWarehouseIds = new List<int> { warehouseId.Value };
                }
                else
                {
                    // Default to all warehouses managed by this manager
                    targetWarehouseIds = warehouses.Select(w => w.Id).ToList();
                }

                var result = await _dashboardService.GetInventoryTrendAsync(startDate, endDate, targetWarehouseIds);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                // ManageId manages no warehouses
                return Ok(new { trend = new List<object>(), pending = new { }, message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống: {ex.Message}");
            }
        }
    }
}
