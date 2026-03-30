using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Application.IServices;
using System.Application.DTOs.Maintenance;
using System.Security.Claims;
using System.Threading.Tasks;

namespace System.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [SwaggerResponse(StatusCodes.Status200OK, Description = "No active maintenance")]
    [SwaggerResponse(StatusCodes.Status200OK, Description = "Active maintenance found", Type = typeof(object))]
    public class MaintenanceController : ControllerBase
    {
        private readonly IMaintenanceService _maintenanceService;

        public MaintenanceController(IMaintenanceService maintenanceService)
        {
            _maintenanceService = maintenanceService;
        }

        [HttpGet("status")]
        [AllowAnonymous]
        [SwaggerOperation(Summary = "Get active maintenance status")]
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
        [SwaggerOperation(Summary = "Get paginated list of maintenance tickets")]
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
        [SwaggerOperation(Summary = "Get maintenance ticket by ID")]
        [SwaggerResponse(StatusCodes.Status200OK, Description = "Ticket found")]
        [SwaggerResponse(StatusCodes.Status404NotFound, Description = "Ticket not found")]
        public async Task<IActionResult> GetById(string id)
        {
            var ticket = await _maintenanceService.GetByIdAsync(id);
            if (ticket == null) return NotFound();
            return Ok(ticket);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [SwaggerOperation(Summary = "Create new maintenance ticket")]
        [SwaggerResponse(StatusCodes.Status201Created, Description = "Ticket created successfully")]
        [SwaggerResponse(StatusCodes.Status409Conflict, Description = "Overlapping maintenance window or validation failed")]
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
        [SwaggerOperation(Summary = "Update maintenance ticket")]
        [SwaggerResponse(StatusCodes.Status204NoContent, Description = "Ticket updated successfully")]
        [SwaggerResponse(StatusCodes.Status404NotFound, Description = "Ticket not found")]
        [SwaggerResponse(StatusCodes.Status409Conflict, Description = "Overlapping maintenance window or validation failed")]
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
        [SwaggerOperation(Summary = "Cancel maintenance ticket")]
        [SwaggerResponse(StatusCodes.Status204NoContent, Description = "Ticket cancelled successfully")]
        [SwaggerResponse(StatusCodes.Status404NotFound, Description = "Ticket not found")]
        public async Task<IActionResult> Delete(string id)
        {
            var success = await _maintenanceService.DeleteTicketAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}


