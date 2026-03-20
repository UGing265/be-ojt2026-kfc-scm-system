using Inventory.Application.DTOs.InventoryAdjustment;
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
            return int.TryParse(claim?.Value, out var managerId) && managerId > 0 ? managerId : null;
        }

        private int? GetUserIdFromClaims()
        {
            var claim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            return int.TryParse(claim?.Value, out var userId) ? userId : null;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateVoucher([FromBody] CreateVoucherRequest request)
        {
            if (request == null || request.Items == null || !request.Items.Any())
                return BadRequest("Danh sách kiểm kê không hợp lệ");

            try
            {
                var managerId = GetManagerIdFromClaims();
                var userId = GetUserIdFromClaims();

                var createdVouchers = await _voucherService.CreateInventoryVoucher(request, managerId, userId);

                return Ok(new
                {
                    Message = "Tạo voucher thành công",
                    Vouchers = createdVouchers
                });
            }
            catch (Exception ex) when (ex is ArgumentException || ex is KeyNotFoundException)
            {
                return BadRequest(ex.Message);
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

                var completedVouchers = await _voucherService.CompleteInventoryVoucher(request, managerId, userId);

                return Ok(new
                {
                    Message = "Hoàn tất kiểm kê thành công",
                    CompletedVouchers = completedVouchers
                });
            }
            catch (Exception ex) when (ex is ArgumentException || ex is KeyNotFoundException)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống: {ex.Message}");
            }
        }

        [HttpGet("inventories")]
        public async Task<IActionResult> GetInventories([FromQuery] int? warehouseId = null)
        {
            try
            {
                var managerId = GetManagerIdFromClaims();
                var userId = GetUserIdFromClaims();

                var locations = await _voucherService.GetLocationsByManagerId(managerId, userId, warehouseId);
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
            catch (Exception ex) when (ex is ArgumentException || ex is KeyNotFoundException)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống: {ex.Message}");
            }
        }

        [HttpGet("adjustments/assignee/{assigneeId}")]
        public async Task<IActionResult> GetAdjustmentsByAssignee(
            int assigneeId, [FromQuery] string? status = null, [FromQuery] int? lotId = null,
            [FromQuery] int? locationId = null, [FromQuery] int? warehouseId = null)
        {
            try
            {
                var adjustments = await _voucherService.GetInventoryAdjustmentByAssigneeIdAsync(
                    assigneeId, status, lotId, locationId, warehouseId);

                return Ok(adjustments);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is KeyNotFoundException)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống: {ex.Message}");
            }
        }

        [HttpGet("adjustments/manager")]
        public async Task<IActionResult> GetAdjustmentsForManager(
            [FromQuery] string? status = null, [FromQuery] int? lotId = null,
            [FromQuery] int? locationId = null, [FromQuery] int? warehouseId = null)
        {
            try
            {
                var managerId = GetManagerIdFromClaims();
                var userId = GetUserIdFromClaims();

                var adjustments = await _voucherService.GetInventoryAdjustmentsForManagerAsync(
                    userId ?? 0, managerId, status, lotId, locationId, warehouseId);

                return Ok(adjustments);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is KeyNotFoundException)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống: {ex.Message}");
            }
        }
        [HttpPut("transaction/{transactionId}/clear")]
        public async Task<IActionResult> ClearByTransaction(int transactionId)
        {
            try
            {
                await _voucherService.ClearByTransactionAsync(transactionId);
                return Ok(new { Message = $"Đã clear số đếm cho Transaction {transactionId}" });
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

     
        [HttpPut("draft/clear")]
        public async Task<IActionResult> ClearAllDraftAdjustments()
        {
            try
            {
                await _voucherService.ClearAllDraftAdjustmentsAsync();
                return Ok(new { Message = "Đã clear toàn bộ số đếm của các phiếu kiểm kê Draft" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống: {ex.Message}");
            }
        }
    }
}

