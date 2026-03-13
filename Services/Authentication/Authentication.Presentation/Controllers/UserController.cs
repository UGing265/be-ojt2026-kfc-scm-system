using Authentication.Application.DTOs.Common;
using Authentication.Application.DTOs.User;
using Authentication.Application.IServices;
using Authentication.Application.Validations.User;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;

namespace Authentication.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userservice;
        private readonly ILogger<UserController> _logger;

        public UserController(
            IUserService userservice,
            ILogger<UserController> logger)
        {
            _userservice = userservice;
            _logger = logger;
        }

        [HttpGet]
        [Authorize]
        [SwaggerOperation(Summary = "Get a paginated list of all users (Logged-in users only)")]
        [SwaggerResponse(200, "Paginated list of users retrieved successfully", typeof(PagedResponse<GetAllUsersResponse>))]
        [SwaggerResponse(401, "Unauthorized access", typeof(ErrorResponse))]
        public async Task<IActionResult> GetAllUsers([FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10)
        {
            var pagedResult = await _userservice.GetUsersPaginatedAsync(pageIndex, pageSize);
            return Ok(pagedResult);
        }

        [HttpGet("{id}")]
        [Authorize]
        [SwaggerOperation(Summary = "Get details of a specific user by ID (Logged-in users only)")]
        [SwaggerResponse(200, "User details retrieved successfully", typeof(GetUserByIdResponse))]
        [SwaggerResponse(401, "Unauthorized access", typeof(ErrorResponse))]
        [SwaggerResponse(404, "User not found", typeof(ErrorResponse))]
        public async Task<IActionResult> GetUserById([FromRoute] int id)
        {
            var user = await _userservice.GetUserByIdAsync(id);
            if (user == null)
                return NotFound(new ErrorResponse { Message = "User not found" });

            return Ok(user);
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Create a new user account for Administrator (use getall-role so choose roleid. {Currently this is a create setup for testing so no verify email gonna be sended.} ")]
        [SwaggerResponse(201, "User created successfully")]
        [SwaggerResponse(400, "Invalid request payload", typeof(ValidationErrorResponse))]
        [SwaggerResponse(401, "Unauthorized access", typeof(ErrorResponse))]
        [SwaggerResponse(500, "Internal server error", typeof(ErrorResponse))]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
        {
            var validation = new CreateUserValidation();
            var validationResult = await validation.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));
            }

            try
            {
                var result = await _userservice.CreateUserAsync(request);

                return CreatedAtAction(
                    nameof(GetUserById),
                    new { id = result.Id },
                    result);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validation error during user creation for {Username}", request.Username);
                return BadRequest(new ErrorResponse
                {
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user creation for {Username}", request.Username);
                return StatusCode(500, new ErrorResponse { Message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [SwaggerOperation(Summary = "Update user info")]
        [SwaggerResponse(200, "User updated successfully")]
        [SwaggerResponse(400, "Invalid request payload", typeof(ValidationErrorResponse))]
        [SwaggerResponse(401, "Unauthorized access", typeof(ErrorResponse))]
        [SwaggerResponse(403, "Forbidden: Admin role required", typeof(ErrorResponse))]
        [SwaggerResponse(404, "User not found", typeof(ErrorResponse))]
        [SwaggerResponse(500, "Internal server error", typeof(ErrorResponse))]
        public async Task<IActionResult> UpdateUser([FromRoute] int id, [FromBody] UpdateUserRequest request)
        {
            var validation = new UpdateUserValidation();
            var validationResult = await validation.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));
            }

            try
            {
                var result = await _userservice.UpdateUserAsync(request, id);

                if (result == null)
                {
                    return NotFound(new ErrorResponse { Message = "User not found" });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user update for ID {UserId}", id);
                return StatusCode(500, new ErrorResponse { Message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Soft delete a user account (Admin only)")]
        [SwaggerResponse(204, "User deleted successfully")]
        [SwaggerResponse(401, "Unauthorized access", typeof(ErrorResponse))]
        [SwaggerResponse(403, "Forbidden: Admin role required", typeof(ErrorResponse))]
        [SwaggerResponse(404, "User not found", typeof(ErrorResponse))]
        public async Task<IActionResult> SoftDeleteUser(int id)
        {
            var result = await _userservice.SoftDeleteUserAsync(id);
            if (!result) return NotFound(new ErrorResponse { Message = "User not found" });
            return NoContent();
        }

        [HttpPost("{id}/reactivate")]
        [SwaggerOperation(Summary = "Reactivate a locked/deleted user account (Admin only)")]
        [SwaggerResponse(204, "User reactivated successfully")]
        [SwaggerResponse(401, "Unauthorized access", typeof(ErrorResponse))]
        [SwaggerResponse(403, "Forbidden: Admin role required", typeof(ErrorResponse))]
        [SwaggerResponse(404, "User not found", typeof(ErrorResponse))]
        public async Task<IActionResult> ReactivateUser(int id)
        {
            var result = await _userservice.ReactivateUserAsync(id);
            if (!result) return NotFound(new ErrorResponse { Message = "User not found" });
            return NoContent();
        }

        [HttpPut("{id}/password")]
        public async Task<IActionResult> UpdateUserPassword([FromRoute] int id, [FromBody] UpdateUserPasswordRequest request)
        {
            var validation = new UpdateUserPasswordValidation();
            var validationResult = await validation.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));
            }

            try
            {
                var result = await _userservice.UpdateUserPasswordAsync(request, id);

                if (result == null)
                {
                    return NotFound(new ErrorResponse { Message = "User not found" });
                }

                return Ok(new { message = "User password updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user update for ID {UserId}", id);
                return StatusCode(500, new ErrorResponse { Message = ex.Message });
            }
        }

        [SwaggerResponse(200, "User role updated successfully")]
        [SwaggerResponse(400, "Invalid request payload", typeof(ValidationErrorResponse))]
        [SwaggerResponse(401, "Unauthorized access", typeof(ErrorResponse))]
        [SwaggerResponse(403, "Forbidden: Admin role required", typeof(ErrorResponse))]
        [SwaggerResponse(404, "User not found", typeof(ErrorResponse))]
        [SwaggerResponse(500, "Internal server error", typeof(ErrorResponse))]
        [HttpPut("{id}/user-role(admin)")]
        public async Task<IActionResult> UpdateUserForAdmin([FromRoute] int id, [FromBody] UpdateUserForAdminRequest request)
        {
            try
            {
                var result = await _userservice.UpdateUserForAdminAsync(request, id);
                if (result == null)
                {
                    return NotFound(new ErrorResponse { Message = "User not found" });
                }
                return Ok(new { message = "User updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user update for ID {UserId}", id);
                return StatusCode(500, new ErrorResponse { Message = ex.Message });
            }
        }




        [HttpPut("{staffId}/assign-manager/{managerId}")]
        [SwaggerOperation(Summary = "Assign a manager to a staff user (Admin/Manager only)")]
        [SwaggerResponse(200, "Manager assigned successfully")]
        [SwaggerResponse(400, "Validation/business error", typeof(ErrorResponse))]
        [SwaggerResponse(401, "Unauthorized access", typeof(ErrorResponse))]
        [SwaggerResponse(500, "Internal server error", typeof(ErrorResponse))]
        public async Task<IActionResult> AssignManager(int staffId, int managerId)
        {
            try
            {
                await _userservice.AssignManagerIdAsync(staffId, managerId);
                return Ok(new { message = "Manager assigned successfully" });
            }
            catch (Exception ex)
            {
                // Business/validation errors (e.g. invalid role, user not found)
                if (ex is InvalidOperationException)
                {
                    return BadRequest(new ErrorResponse { Message = ex.Message });
                }
                _logger.LogError(ex, "Error assigning manager {ManagerId} to staff {StaffId}", managerId, staffId);
                return StatusCode(500, new ErrorResponse { Message = ex.Message });
            }
        }


        [HttpPut("{staffId}/unassign-manager")]
        [SwaggerOperation(Summary = "Unassign manager from a staff user (Admin can unassign anyone; Manager only their own staff)")]
        [SwaggerResponse(200, "Manager unassigned successfully")]
        [SwaggerResponse(400, "Validation/business error", typeof(ErrorResponse))]
        [SwaggerResponse(401, "Unauthorized access", typeof(ErrorResponse))]
        [SwaggerResponse(500, "Internal server error", typeof(ErrorResponse))]
        public async Task<IActionResult> UnassignManager(int staffId)
        {
            try
            {
                var actingUserIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var actingRoleName = User.FindFirst(ClaimTypes.Role)?.Value;
                if (string.IsNullOrWhiteSpace(actingUserIdClaim) || string.IsNullOrWhiteSpace(actingRoleName))
                {
                    return Unauthorized(new ErrorResponse { Message = "Invalid user context." });
                }
                var actingUserId = int.Parse(actingUserIdClaim);
                await _userservice.UnAssignManagerAsync(staffId, actingUserId, actingRoleName);
                return Ok(new { message = "Manager unassigned successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ErrorResponse { Message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error unassigning manager from staff {StaffId}", staffId);
                return StatusCode(500, new ErrorResponse { Message = ex.Message });
            }
        }





    }
}
