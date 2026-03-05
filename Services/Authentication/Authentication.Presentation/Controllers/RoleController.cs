using Authentication.Application.IRepositories;
using Authentication.Application.IServices;
using Authentication.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Authentication.Application.DTOs.Common;
using Swashbuckle.AspNetCore.Annotations;

namespace Authentication.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;
        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet]
        [SwaggerOperation(Summary = "Get a list of all roles in the system (Admin only)")]
        [SwaggerResponse(200, "List of roles retrieved successfully", typeof(IEnumerable<Role>))]
        [SwaggerResponse(401, "Unauthorized access", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        [SwaggerResponse(403, "Forbidden: Admin role required", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        public async Task<IActionResult> GetAllRoles()
        {
            var roles = await _roleService.GetAllRolesAsync();
            return Ok(roles);
        }

        [HttpGet("{id}")]
        [SwaggerOperation(Summary = "Get the details of a specific Role by ID (Admin only)")]
        [SwaggerResponse(200, "Role details retrieved successfully", typeof(Role))]
        [SwaggerResponse(401, "Unauthorized access", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        [SwaggerResponse(403, "Forbidden: Admin role required", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        [SwaggerResponse(404, "Role not found", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        public async Task<IActionResult> GetRoleById(int id)
        {
            var role = await _roleService.GetRoleByIdAsync(id);
            if (role == null)
                return NotFound(new ErrorResponse { Message = "Role not found" });
            return Ok(role);
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Create a new Role (Admin only)")]
        [SwaggerResponse(201, "Role created successfully", typeof(Role))]
        [SwaggerResponse(401, "Unauthorized access", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        [SwaggerResponse(403, "Forbidden: Admin role required", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        public async Task<IActionResult> CreateRole([FromBody] Role role)
        {
            var createdRole = await _roleService.CreateRoleAsync(role);
            return CreatedAtAction(nameof(GetRoleById), new { id = createdRole.Id }, createdRole);
        }

        [HttpPut("{id}")]
        [SwaggerOperation(Summary = "Update details of an existing Role (Admin only)")]
        [SwaggerResponse(200, "Role updated successfully", typeof(Role))]
        [SwaggerResponse(400, "Invalid request payload", typeof(Authentication.Application.DTOs.Common.ValidationErrorResponse))]
        [SwaggerResponse(401, "Unauthorized access", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        [SwaggerResponse(403, "Forbidden: Admin role required", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        public async Task<IActionResult> UpdateRole(int id, [FromBody] Role role)
        {
            if (id != role.Id)
                return BadRequest(new ErrorResponse { Message = "Role ID mismatch" });
            var updatedRole = await _roleService.UpdateRoleAsync(role, id);
            return Ok(updatedRole);
        }

        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Permanently remove a Role from the system (Admin only)")]
        [SwaggerResponse(204, "Role deleted successfully")]
        [SwaggerResponse(401, "Unauthorized access", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        [SwaggerResponse(403, "Forbidden: Admin role required", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        [SwaggerResponse(404, "Role not found", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        public async Task<IActionResult> DeleteRole(int id)
        {
            var result = await _roleService.DeleteRoleAsync(id);
            if (!result)
                return NotFound(new ErrorResponse { Message = "Role not found" });
            return NoContent();
        }
    }
}
