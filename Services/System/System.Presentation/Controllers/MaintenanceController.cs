using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Application.IServices;
using System.Application.DTOs.Maintenance;
using System.Security.Claims;
using System.Threading.Tasks;

namespace System.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MaintenanceController : ControllerBase
    {
        private readonly IMaintenanceService _maintenanceService;

        public MaintenanceController(IMaintenanceService maintenanceService)
        {
            _maintenanceService = maintenanceService;
        }

        [HttpGet("status")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStatus()
        {
            var active = await _maintenanceService.GetActiveMaintenanceAsync();
            if (active == null)
            {
                return Ok(new { isActive = false });
            }

            return Ok(new
            {
                isActive = true,
                id = active.id,
                reason = active.reason,
                startTime = active.startTime,
                endTime = active.endTime,
                status = active.status
            });
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? keyword = null)
        {
            var (items, totalCount) = await _maintenanceService.GetPagedMaintenanceAsync(page, pageSize, keyword);
            return Ok(new
            {
                items,
                totalCount,
                page,
                pageSize
            });
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(MaintenanceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(string id)
        {
            var ticket = await _maintenanceService.GetByIdAsync(id);
            if (ticket == null) return NotFound();
            return Ok(ticket);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(MaintenanceResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create([FromBody] CreateMaintenanceRequest request)
        {
            try
            {
                var createdBy = User.FindFirstValue(ClaimTypes.Name) ?? "Admin";
                var created = await _maintenanceService.CreateTicketAsync(request, createdBy);
                return CreatedAtAction(nameof(GetById), new { id = created.id }, created);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateMaintenanceRequest request)
        {
            try
            {
                var success = await _maintenanceService.UpdateTicketAsync(id, request);
                if (!success) return NotFound();
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(string id)
        {
            var success = await _maintenanceService.DeleteTicketAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}


