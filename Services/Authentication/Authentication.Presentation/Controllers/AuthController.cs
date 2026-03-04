using Authentication.Application.DTOs.Login;
using Authentication.Application.IRepositories;
using Authentication.Application.IServices;
using Authentication.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Authentication.Application.DTOs.Common;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;

namespace Authentication.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthenticationService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthenticationService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [SwaggerOperation(Summary = "Login to the system")]
    [SwaggerResponse(200, "JWT Token returned successfully")]
    [SwaggerResponse(400, "Invalid request payload", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
    [SwaggerResponse(401, "Invalid credentials", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
    [SwaggerResponse(500, "Internal server error", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(new ValidationErrorResponse { Message = "Invalid request data", Errors = errors });
            }

            var result = await _authService.LoginAsync(request);

            if (result == null)
            {
                return Unauthorized(new ErrorResponse { Message = "Invalid credentials" });
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("Invalid username") || ex.Message.Contains("not active"))
            {
                _logger.LogWarning(ex, "Unauthorized login attempt for {EmailOrUsername}", request.EmailOrUsername);
                return Unauthorized(new ErrorResponse { Message = ex.Message });
            }

            _logger.LogError(ex, "Error during login attempt for {EmailOrUsername}", request.EmailOrUsername);
            return StatusCode(500, new ErrorResponse { Message = "Internal server error" });
        }
    }

    [HttpGet("profile")]
    [Authorize]
    [SwaggerOperation(Summary = "Get the profile of the currently logged-in User")]
    [SwaggerResponse(200, "User profile retrieved successfully")]
    [SwaggerResponse(401, "Unauthorized access", typeof(Authentication.Application.DTOs.Common.ErrorResponse))]
    public IActionResult GetProfile()
    {
        try
        {
            // Get user info from JWT claims
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var username = User.FindFirst(ClaimTypes.Name)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var fullname = User.FindFirst("Fullname")?.Value;
            var phone = User.FindFirst("Phone")?.Value;

            return Ok(new 
            {
                id = userId,
                username = username,
                email = email,
                fullname = fullname,
                phone = phone,
                role = role
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user profile");
            return StatusCode(500, new ErrorResponse { Message = "Internal server error" });
        }
    }

}
