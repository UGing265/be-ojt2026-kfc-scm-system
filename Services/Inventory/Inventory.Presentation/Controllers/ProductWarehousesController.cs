using Inventory.Application.DTOs.ProductWarehouse;
using Inventory.Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;

namespace Inventory.Presentation.Controllers;

[ApiController]
[Route("api/v1/inventory/product-warehouses")] // Matches frontend path
[Authorize]
public class ProductWarehousesController : ControllerBase
{
    private readonly IProductWarehouseService _productWarehouseService;

    public ProductWarehousesController(IProductWarehouseService productWarehouseService)
    {
        _productWarehouseService = productWarehouseService;
    }

    private int? GetManagerIdFromClaims()
    {
        var claim = User.Claims.FirstOrDefault(c => c.Type == "ManagerId");
        if (int.TryParse(claim?.Value, out var managerId))
            return managerId;
        return null;
    }

    private int? GetUserIdFromClaims()
    {
        var claim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier || c.Type == "id" || c.Type == "UserId");
        return int.TryParse(claim?.Value, out var userId) ? userId : null;
    }

    [HttpGet]
    [SwaggerOperation(Summary = "Lấy tất cả sản phẩm trong các kho (hỗ trợ đọc từ query hoặc token)")]
    public async Task<IActionResult> GetAll([FromQuery] int? managerId = null)
    {
        var filterId = managerId ?? GetManagerIdFromClaims() ?? GetUserIdFromClaims();
        var result = await _productWarehouseService.GetAllAsync(filterId);
        return Ok(result);
    }

    [HttpGet("warehouse/{warehouseId}")]
    [SwaggerOperation(Summary = "Lấy danh sách sản phẩm theo kho")]
    public async Task<IActionResult> GetByWarehouseId(int warehouseId)
    {
        var managerId = GetManagerIdFromClaims();
        var userId = GetUserIdFromClaims();
        var result = await _productWarehouseService.GetByWarehouseIdAsync(warehouseId, managerId, userId);
        return Ok(result);
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Thêm sản phẩm vào kho")]
    public async Task<IActionResult> AddProductToWarehouse([FromBody] AddProductWarehouseDto request)
    {
        try
        {
            var userId = GetUserIdFromClaims();
            var managerId = GetManagerIdFromClaims();
            var result = await _productWarehouseService.AddProductToWarehouseAsync(request, userId, managerId);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { Message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [SwaggerOperation(Summary = "Xóa (soft delete) sản phẩm khỏi kho")]
    public async Task<IActionResult> RemoveProductFromWarehouse(int id)
    {
        try
        {
            var managerId = GetManagerIdFromClaims();
            var userId = GetUserIdFromClaims();
            await _productWarehouseService.RemoveProductFromWarehouseAsync(id, managerId, userId);
            return Ok(new { message = "Xóa sản phẩm khỏi kho thành công", id = id });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { Message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new { Message = ex.Message });
        }
    }

    [HttpPut("{id}/status")]
    [SwaggerOperation(Summary = "Chỉnh sửa trạng thái sản phẩm trong kho")]
    public async Task<IActionResult> ChangeStatus(int id, [FromBody] ChangeStatusProductWarehouseDto request)
    {
        try
        {
            var managerId = GetManagerIdFromClaims();
            var userId = GetUserIdFromClaims();
            var result = await _productWarehouseService.ChangeStatusAsync(id, request.IsActive, managerId, userId);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { Message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new { Message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Message = ex.Message });
        }
    }
}
