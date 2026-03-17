using Inventory.Application.DTOs.InventoryAdjustment;
using Inventory.Application.DTOs.PurchaseOrder;
using Inventory.Application.IServices;
using Inventory.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Inventory.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class InventoryAdjustmentController : ControllerBase
    {
        private readonly IInventoryVoucherService _voucherService;

        public InventoryAdjustmentController(IInventoryVoucherService voucherService)
        {
            _voucherService = voucherService;
        }


        private int? GetManagerIdFromClaims()
        {
            var claim = User.Claims.FirstOrDefault(c => c.Type == "ManagerId");
            if (claim != null && int.TryParse(claim.Value, out var managerId) && managerId > 0)
            {
                return managerId;
            }

            return null;
        }

        private int? GetUserIdFromClaims()
        {
            var claim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            return int.TryParse(claim?.Value, out var userId) ? userId : null;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateVoucher([FromBody] CreateVoucherRequest request)
        {
            if (request?.CurrentInventoryIds == null || !request.CurrentInventoryIds.Any())
                return BadRequest("Danh sách inventory id không hợp lệ");

            try
            {
                var managerId = GetManagerIdFromClaims();
                var userId = GetUserIdFromClaims();

                var createdVouchers = await _voucherService.CreateInventoryVoucher(
                    request.CurrentInventoryIds, managerId, userId);

                var response = new
                {
                    Message = "Tạo voucher thành công",
                    InventoryIds = request.CurrentInventoryIds,
                    Vouchers = createdVouchers
                };

                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống: {ex.Message}");
            }
        }

        [HttpPost("complete")]
        public async Task<IActionResult> CompleteVoucher([FromBody] CompleteAdjustmentDto request)
        {
            if (request == null || request.CompleteAdjustmentLists == null || !request.CompleteAdjustmentLists.Any())
                return BadRequest("Dữ liệu hoàn tất kiểm kê không hợp lệ");

            try
            {
                var managerId = GetManagerIdFromClaims();
                var userId = GetUserIdFromClaims();

                var completedVouchers = await _voucherService.CompleteInventoryVoucher(
                    request, managerId, userId);

                var response = new
                {
                    Message = "Hoàn tất kiểm kê thành công",
                    CompletedVouchers = completedVouchers
                };

                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống: {ex.Message}");
            }
        }

        [HttpGet("inventories")]
        public async Task<IActionResult> GetInventories()
        {
            try
            {
                var managerId = GetManagerIdFromClaims();
                var userId = GetUserIdFromClaims();
                var locations = await _voucherService.GetLocationsByManagerId(managerId, userId);
                var inventories = await _voucherService.GetCurrentInventoriesByManagerOrUser(managerId, userId);

                if (inventories == null || !inventories.Any())
                    return NotFound("Không tìm thấy inventory nào");

                var response = inventories.Select(inv => new
                {
                    inv.Id,
                    inv.ProductId,
                    inv.Quantity,
                    inv.ReservedQuantity,
                    inv.LotId,
                    Location = new
                    {
                        inv.Location.Id,
                        inv.Location.Name,
                        inv.Location.WarehouseId
                    }
                });

                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống: {ex.Message}");
            }
        }
        [HttpGet("current")]
        public async Task<IActionResult> GetCurrentInventories([FromQuery] int? warehouseId = null)
        {
            try
            {
                var managerId = GetManagerIdFromClaims();
                var userId = GetUserIdFromClaims();

                var inventories = await _voucherService.GetCurrentInventoriesByManagerOrUser(managerId, userId, warehouseId);

                if (inventories == null || !inventories.Any())
                    return NotFound("Không tìm thấy inventory nào");

                var response = inventories.Select(inv => new
                {
                    inv.Id,
                    inv.ProductId,
                    inv.Quantity,
                    inv.ReservedQuantity,
                    inv.LotId,
                    Location = new
                    {
                        inv.Location.Id,
                        inv.Location.Name,
                        inv.Location.WarehouseId
                    }
                });

                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống: {ex.Message}");
            }
        }
    }
}

