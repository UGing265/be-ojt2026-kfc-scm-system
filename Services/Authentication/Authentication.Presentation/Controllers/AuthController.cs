using Authentication.Application.DTOs.Login;
using Authentication.Application.IRepositories;
using Authentication.Application.IServices;
using Authentication.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Authentication.Application.DTOs.Common;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;
using Authentication.Application.Validations.Login;

namespace Authentication.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AuthController : ControllerBase
{
    private readonly IAuthenticationService _authService;
    private readonly ILogger<AuthController> _logger;
    private readonly IUnitOfWork _unitOfWork;

    public AuthController(IAuthenticationService authService, ILogger<AuthController> logger, IUnitOfWork unitOfWork)
    {
        _authService = authService;
        _logger = logger;
        _unitOfWork = unitOfWork;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [SwaggerOperation(Summary = "Login to the system")]
    [SwaggerResponse(200, "JWT Token returned successfully")]
    [SwaggerResponse(400, "Invalid request payload", typeof(ErrorResponse))]
    [SwaggerResponse(401, "Invalid credentials", typeof(ErrorResponse))]
    [SwaggerResponse(500, "Internal server error", typeof(ErrorResponse))]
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

    [HttpGet("current-profile")]
    [Authorize]
    [SwaggerOperation(Summary = "Get the profile of the currently logged-in User")]
    [SwaggerResponse(200, "User profile retrieved successfully")]
    [SwaggerResponse(401, "Unauthorized access", typeof(ErrorResponse))]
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
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        var validation = new ForgotPasswordValidation();
        var validationResult = validation.Validate(request);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            throw new Exception($"Validation failed: {errors}");
        }

        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { message = "Invalid request data", errors = ModelState });
            }
            await _authService.SendOtpAsync(request);
            return Ok(new { message = "OTP sent to your email." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during forgot password attempt for {Email}", request.Email);
            return StatusCode(500, new { message = "Internal server error" });
        }
    }

    [HttpPost("reset-password/otp")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { message = "Invalid request data", errors = ModelState });
            }
            await _authService.ResetPasswordAsync(request);
            return Ok(new { message = "Password reset successful." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during password reset attempt for {Email}", request.Email);
            return StatusCode(500, new { message = "Internal server error" });
        }
    }

}
