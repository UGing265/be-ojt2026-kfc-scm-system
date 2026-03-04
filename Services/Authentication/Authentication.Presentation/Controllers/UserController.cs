using Authentication.Application.IRepositories;
using Authentication.Application.DTOs.User;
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
    public class UserController : ControllerBase
    {
        private readonly IUserService _userservice;
        private readonly ILogger<UserController> _logger;
        
        public UserController(IUserService userservice, ILogger<UserController> logger)
        {
            _userservice = userservice;
            _logger = logger;
        }

        [HttpGet]
        [Authorize]
        [SwaggerOperation(Summary = "Get a paginated list of all users (Logged-in users only)")]
        [SwaggerResponse(200, "Paginated list of users retrieved successfully", typeof(Authentication.Application.DTOs.Common.PagedResponse<GetAllUsersResponse>))]
        [SwaggerResponse(401, "Unauthorized access", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        public async Task<IActionResult> GetAllUsers([FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10)
        {
            var pagedResult = await _userservice.GetUsersPaginatedAsync(pageIndex, pageSize);
            return Ok(pagedResult);
        }

        [HttpGet("{id}")]
        [Authorize]
        [SwaggerOperation(Summary = "Get details of a specific user by ID (Logged-in users only)")]
        [SwaggerResponse(200, "User details retrieved successfully", typeof(GetUserByIdResponse))]
        [SwaggerResponse(401, "Unauthorized access", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        [SwaggerResponse(404, "User not found", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        public async Task<IActionResult> GetUserById([FromRoute] int id)
        {
            var user = await _userservice.GetUserByIdAsync(id);
            if (user == null)
                return NotFound(new ErrorResponse { Message = "User not found" });

            return Ok(user);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [SwaggerOperation(Summary = "Create a new user account with a specific role (Admin only)")]
        [SwaggerResponse(201, "User created successfully")]
        [SwaggerResponse(400, "Invalid request payload", typeof(Authentication.Application.DTOs.Common.ValidationErrorResponse))]
        [SwaggerResponse(401, "Unauthorized access", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        [SwaggerResponse(403, "Forbidden: Admin role required", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        [SwaggerResponse(500, "Internal server error", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for user creation request");
                    return BadRequest(new ValidationErrorResponse { 
                        Message = "Invalid request data", 
                        Errors = ModelState.Values
                            .SelectMany(v => v.Errors)
                            .Select(e => e.ErrorMessage)
                            .ToList()
                    });
                }

                var result = await _userservice.CreateUserAsync(request);

                return CreatedAtAction(
                    nameof(GetUserById), 
                    new { id = result.Id }, 
                    result);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validation error during user creation for {Username}", request.Username);
                return BadRequest(new ErrorResponse { 
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user creation for {Username}", request.Username);
                return StatusCode(500, new ErrorResponse { Message = "Internal server error" });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        [SwaggerOperation(Summary = "Update user account details (Admin only)")]
        [SwaggerResponse(200, "User updated successfully")]
        [SwaggerResponse(400, "Invalid request payload", typeof(Authentication.Application.DTOs.Common.ValidationErrorResponse))]
        [SwaggerResponse(401, "Unauthorized access", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        [SwaggerResponse(403, "Forbidden: Admin role required", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        [SwaggerResponse(404, "User not found", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        [SwaggerResponse(500, "Internal server error", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        public async Task<IActionResult> UpdateUser([FromRoute] int id, [FromBody] UpdateUserRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new ValidationErrorResponse { 
                        Message = "Invalid request data", 
                        Errors = ModelState.Values
                            .SelectMany(v => v.Errors)
                            .Select(e => e.ErrorMessage)
                            .ToList()
                    });
                }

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
                return StatusCode(500, new ErrorResponse { Message = "Internal server error" });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        [SwaggerOperation(Summary = "Soft delete a user account (Admin only)")]
        [SwaggerResponse(204, "User deleted successfully")]
        [SwaggerResponse(401, "Unauthorized access", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        [SwaggerResponse(403, "Forbidden: Admin role required", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        [SwaggerResponse(404, "User not found", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        public async Task<IActionResult> SoftDeleteUser(int id)
        {
            var result = await _userservice.SoftDeleteUserAsync(id);
            if (!result) return NotFound(new ErrorResponse { Message = "User not found" });
            return NoContent();
        }

        [HttpPost("{id}/reactivate")]
        [Authorize(Roles = "Admin")]
        [SwaggerOperation(Summary = "Reactivate a locked/deleted user account (Admin only)")]
        [SwaggerResponse(204, "User reactivated successfully")]
        [SwaggerResponse(401, "Unauthorized access", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        [SwaggerResponse(403, "Forbidden: Admin role required", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        [SwaggerResponse(404, "User not found", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
        public async Task<IActionResult> ReactivateUser(int id)
        {
            var result = await _userservice.ReactivateUserAsync(id);
            if (!result) return NotFound(new ErrorResponse { Message = "User not found" });
            return NoContent();
        }
    }
}
