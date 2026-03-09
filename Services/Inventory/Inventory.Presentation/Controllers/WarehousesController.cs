using Inventory.Application.DTOs;
using Inventory.Application.IServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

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
    public async Task<IActionResult> GetAll()
    {
        var warehouses = await _warehouseService.GetAllAsync();
        return Ok(warehouses);
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActives()
    {
        var warehouses = await _warehouseService.GetActivesAsync();
        return Ok(warehouses);
    }

    [HttpGet("inactive")]
    public async Task<IActionResult> GetInactives()
    {
        var warehouses = await _warehouseService.GetInactivesAsync();
        return Ok(warehouses);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var warehouse = await _warehouseService.GetByIdAsync(id);
        if (warehouse == null)
        {
            return NotFound(new { message = $"The warehouse with ID {id} was not found." });
        }

        return Ok(warehouse);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateWarehouseDto dto)
    {
        await _warehouseService.CreateAsync(dto);
        var code = dto.WarehouseCode?.Trim() ?? string.Empty;
        var createdLocations = new[]
        {
            $"{code}/Stock",
            $"{code}/Input",
            $"{code}/Output",
            $"{code}/Packing"
        };

        return StatusCode(201, new
        {
            message = "Warehouse created successfully with default locations.",
            warehouse = dto,
            defaultLocations = createdLocations
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateWarehouseDto dto)
    {
        var updated = await _warehouseService.UpdateAsync(id, dto);
        return Ok(new
        {
            message = "Warehouse updated successfully.",
            warehouse = updated
        });
    }

    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _warehouseService.DeactivateAsync(id);
        return Ok(new { message = "Warehouse deactivated successfully." });
    }

    [HttpPatch("{id:int}/activate")]
    public async Task<IActionResult> Activate(int id)
    {
        await _warehouseService.ActivateAsync(id);
        return Ok(new { message = "Warehouse activated successfully." });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _warehouseService.DeleteAsync(id);
        return Ok(new { message = $"Warehouse with ID {id} has been deleted successfully." });
    }
}
