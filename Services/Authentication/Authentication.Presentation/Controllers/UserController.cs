using Authentication.Application.IRepositories;
using Authentication.Application.DTOs.User;
using Authentication.Application.IServices;
using Authentication.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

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
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userservice.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById([FromRoute] int id)
        {
            var user = await _userservice.GetUserByIdAsync(id);
            if (user == null)
                return NotFound();

            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for user creation request");
                    return BadRequest(new { 
                        message = "Invalid request data", 
                        errors = ModelState.Values
                            .SelectMany(v => v.Errors)
                            .Select(e => e.ErrorMessage)
                            .ToList()
                    });
                }

                var result = await _userservice.CreateUserAsync(request);

                return CreatedAtAction(
                    nameof(GetUserById), 
                    new { id = result.Id }, 
                    new { 
                        message = "User created successfully", 
                        data = result 
                    });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validation error during user creation for {Username}", request.Username);
                return BadRequest(new { 
                    message = ex.Message,
                    error = "VALIDATION_ERROR"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user creation for {Username}", request.Username);
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpPut("{id}/user")]
        public async Task<IActionResult> UpdateUser([FromRoute] int id, [FromBody] UpdateUserRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { 
                        message = "Invalid request data", 
                        errors = ModelState.Values
                            .SelectMany(v => v.Errors)
                            .Select(e => e.ErrorMessage)
                            .ToList()
                    });
                }

                var result = await _userservice.UpdateUserAsync(request, id);

                if (result == null)
                {
                    return NotFound(new { message = "User not found" });
                }

                return Ok(new { 
                    message = "User updated successfully", 
                    data = result 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user update for ID {UserId}", id);
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> SoftDeleteUser(int id)
        {
            var result = await _userservice.SoftDeleteUserAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpPost("{id}/reactivate")]
        public async Task<IActionResult> ReactivateUser(int id)
        {
            var result = await _userservice.ReactivateUserAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
