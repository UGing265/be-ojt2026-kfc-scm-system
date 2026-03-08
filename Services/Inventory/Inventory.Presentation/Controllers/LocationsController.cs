using Inventory.Application.DTOs;
using Inventory.Application.IServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Inventory.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LocationsController : ControllerBase
{
    private readonly ILocationService _locationService;

    public LocationsController(ILocationService locationService)
    {
        _locationService = locationService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var locations = await _locationService.GetAllAsync();
        return Ok(locations);
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActives()
    {
        var locations = await _locationService.GetActivesAsync();
        return Ok(locations);
    }

    [HttpGet("inactive")]
    public async Task<IActionResult> GetInactives()
    {
        var locations = await _locationService.GetInactivesAsync();
        return Ok(locations);
    }

    [HttpGet("warehouse/{warehouseId:int}")]
    public async Task<IActionResult> GetByWarehouseId(int warehouseId)
    {
        var locations = await _locationService.GetByWarehouseIdAsync(warehouseId);
        return Ok(locations);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var location = await _locationService.GetByIdAsync(id);
        if (location == null)
        {
            return NotFound(new { message = $"The location with ID {id} was not found." });
        }

        return Ok(location);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] LocationDto dto)
    {
        var updated = await _locationService.UpdateAsync(id, dto);
        return Ok(new
        {
            message = "Location updated successfully.",
            location = updated
        });
    }

    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _locationService.DeactivateAsync(id);
        return Ok(new { message = "Location deactivated successfully." });
    }

    [HttpPatch("{id:int}/activate")]
    public async Task<IActionResult> Activate(int id)
    {
        await _locationService.ActivateAsync(id);
        return Ok(new { message = "Location activated successfully." });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _locationService.DeleteAsync(id);
        return Ok(new { message = $"Location with ID {id} has been deleted successfully." });
    }
}

