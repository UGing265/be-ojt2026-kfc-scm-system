using Authentication.Application.DTOs.Roles;
using Authentication.Application.IServices;
using Authentication.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Authentication.Application.DTOs.Common;
using Swashbuckle.AspNetCore.Annotations;
using Authentication.Application.Validations.Roles;
using System.ComponentModel.DataAnnotations;

namespace Authentication.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RoleController(
            IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet]
        [SwaggerOperation(Summary = "Get a list of all roles in the system (Admin only)")]
        [SwaggerResponse(200, "List of roles retrieved successfully", typeof(IEnumerable<Role>))]
        [SwaggerResponse(401, "Unauthorized access", typeof(ErrorResponse))]
        [SwaggerResponse(403, "Forbidden: Admin role required", typeof(ErrorResponse))]
        public async Task<IActionResult> GetAllRoles()
        {
            var roles = await _roleService.GetAllRolesAsync();
            return Ok(roles);
        }

        [HttpGet("{id}")]
        [SwaggerOperation(Summary = "Get the details of a specific Role by ID (Admin only)")]
        [SwaggerResponse(200, "Role details retrieved successfully", typeof(Role))]
        [SwaggerResponse(401, "Unauthorized access", typeof(ErrorResponse))]
        [SwaggerResponse(403, "Forbidden: Admin role required", typeof(ErrorResponse))]
        [SwaggerResponse(404, "Role not found", typeof(ErrorResponse))]
        public async Task<IActionResult> GetRoleById(int id)
        {
            var role = await _roleService.GetRoleByIdAsync(id);
            if (role == null)
                return NotFound(new ErrorResponse { Message = "Role not found" });
            return Ok(role);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRole([FromBody] CreateRoleRequest role)
        {
            var validation = new CreateRoleValidation();
            var validationResult = await validation.ValidateAsync(role);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));
            }

            var createdRole = await _roleService.CreateRoleAsync(role);
            return CreatedAtAction(nameof(GetRoleById), new { id = createdRole.Id }, createdRole);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRole([FromRoute] int id, [FromBody] UpdateRoleRequest role)
        {
            if (role == null)
                return BadRequest(new ErrorResponse { Message = "Request body is required" });

            var validation = new UpdateRoleValidation();
            var validationResult = await validation.ValidateAsync(role);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));
            }

            var updatedRole = await _roleService.UpdateRoleAsync(role, id);
            return Ok(updatedRole);
        }

        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Permanently remove a Role from the system (Admin only)")]
        [SwaggerResponse(204, "Role deleted successfully")]
        [SwaggerResponse(401, "Unauthorized access", typeof(ErrorResponse))]
        [SwaggerResponse(403, "Forbidden: Admin role required", typeof(ErrorResponse))]
        [SwaggerResponse(404, "Role not found", typeof(ErrorResponse))]
        public async Task<IActionResult> DeleteRole(int id)
        {
            var result = await _roleService.DeleteRoleAsync(id);
            if (!result)
                return NotFound(new ErrorResponse { Message = "Role not found" });
            return NoContent();
        }
    }
}
