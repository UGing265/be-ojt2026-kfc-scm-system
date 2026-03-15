using Inventory.Application.DTOs;
using Inventory.Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WarehousesController : ControllerBase
{
    private readonly IWarehouseService _warehouseService;

    public WarehousesController(IWarehouseService warehouseService)
    {
        _warehouseService = warehouseService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10,
        [FromQuery] bool? isActive = null, [FromQuery] string? search = null, [FromQuery] int? managerId = null)
    {
        var result = await _warehouseService.GetPaginatedAsync(page, pageSize, isActive, search, managerId);
        return Ok(result);
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllNoPaging()
    {
        var result = await _warehouseService.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var warehouse = await _warehouseService.GetByIdAsync(id);
        if (warehouse == null)
        {
            return NotFound(new { message = "[Warehouse][Get] Không tìm thấy kho." });
        }

        return Ok(warehouse);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateWarehouseDto dto)
    {
        var warehouse = await _warehouseService.CreateAsync(dto);
        return StatusCode(201, new
        {
            message = "[Warehouse][Create] Tạo kho thành công.",
            warehouse
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateWarehouseDto dto)
    {
        var updated = await _warehouseService.UpdateAsync(id, dto);
        return Ok(new
        {
            message = "[Warehouse][Update] Cập nhật kho thành công.",
            warehouse = updated
        });
    }

    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _warehouseService.DeactivateAsync(id);
        return Ok(new { message = "[Warehouse][Deactivate] Ngừng hoạt động kho thành công." });
    }

    [HttpPatch("{id:int}/activate")]
    public async Task<IActionResult> Activate(int id)
    {
        await _warehouseService.ActivateAsync(id);
        return Ok(new { message = "[Warehouse][Activate] Kích hoạt kho thành công." });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _warehouseService.DeleteAsync(id);
        return Ok(new { message = "[Warehouse][Delete] Xóa kho thành công." });
    }
}
