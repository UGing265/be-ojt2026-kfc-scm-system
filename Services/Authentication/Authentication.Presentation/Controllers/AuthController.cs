using Authentication.Application.DTOs.Login;
using Authentication.Application.IRepositories;
using Authentication.Application.IServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Authentication.Application.DTOs.Common;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;
using Authentication.Application.Validations.Login;
using System.ComponentModel.DataAnnotations;

namespace Authentication.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AuthController : ControllerBase
{
    private readonly IAuthenticationService _authService;
    private readonly ILogger<AuthController> _logger;
    private readonly IUnitOfWork _unitOfWork;

    public AuthController(
        IAuthenticationService authService,
        ILogger<AuthController> logger,
        IUnitOfWork unitOfWork)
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
        var validation = new LoginValidation();
        var validationResult = validation.Validate(request);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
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
            var managerId = User.FindFirst("ManagerId")?.Value;

            return Ok(new
            {
                Id = userId,
                Username = username,
                Email = email,
                Fullname = fullname,
                Phone = phone,
                Role = role,
                ManagerId = managerId
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user profile");
            return StatusCode(500, new ErrorResponse { Message = ex.Message });
        }
    }
    [HttpPost("verify-otp")]
    [AllowAnonymous]
    [SwaggerOperation(Summary = "Verify OTP code for password reset")]
    [SwaggerResponse(200, "OTP verified successfully", typeof(VerifyOtpResponse))]
    [SwaggerResponse(400, "Invalid request payload", typeof(ErrorResponse))]
    [SwaggerResponse(500, "Internal server error", typeof(ErrorResponse))]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest request)
    {
        var validation = new VerifyOtpValidation();
        var validationResult = await validation.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var result = await _authService.VerifyOtpAsync(request);
            if (!result.Valid)
            {
                return BadRequest(new ErrorResponse { Message = result.Message });
            }
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during OTP verification");
            return StatusCode(500, new ErrorResponse { Message = ex.Message });
        }
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        var validation = new ForgotPasswordValidation();
        var validationResult = await validation.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            await _authService.SendOtpAsync(request);
            return Ok(new { message = "OTP sent to your email." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during forgot password attempt for {Email}", request.Email);
            return StatusCode(500, new ErrorResponse { Message = ex.Message });
        }
    }

    [HttpPost("reset-password/otp")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var validation = new ResetPasswordValidation();
        var validationResult = await validation.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            await _authService.ResetPasswordAsync(request);
            return Ok(new { message = "Password reset successful." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during password reset attempt for {Email}", request.Email);
            return StatusCode(500, new ErrorResponse { Message = ex.Message });
        }
    }

    [HttpPost("register")]
    [SwaggerOperation(Summary = "Currently this is a register setup for testing so no verify email gonna be sended.")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var validation = new RegisterValidation();
        var validationResult = await validation.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }
        try
        {
            var result = await _authService.RegisterAsync(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during registration attempt for {EmailOrUsername}", request.Email);
            return StatusCode(500, new ErrorResponse { Message = ex.Message });
        }
    }


    [HttpPost("send-verification-email")]
    [AllowAnonymous]
    [SwaggerOperation(Summary = "Resend email verification code")]
    [SwaggerResponse(200, "Verification email sent")]
    [SwaggerResponse(400, "Invalid request", typeof(ErrorResponse))]
    public async Task<IActionResult> SendVerificationEmail([FromBody] SendVerificationEmailRequest request)
    {
        var validation = new SendVerificationEmailValidation();
        var validationResult = await validation.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            await _authService.SendEmailVerificationAsync(request.Email);
            return Ok(new { message = "Verification email sent. Please check your inbox." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending verification email to {Email}", request.Email);
            return StatusCode(500, new ErrorResponse { Message = ex.Message });
        }
    }

    [HttpPost("verify-email")]
    [AllowAnonymous]
    [SwaggerOperation(Summary = "Verify email address")]
    [SwaggerResponse(200, "Email verified successfully", typeof(VerifyEmailResponse))]
    [SwaggerResponse(400, "Invalid verification code", typeof(ErrorResponse))]
    public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailRequest request)
    {
        var validation = new VerifyEmailValidation();
        var validationResult = await validation.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var result = await _authService.VerifyEmailAsync(request);
            if (!result.Valid)
            {
                return BadRequest(new ErrorResponse { Message = result.Message });
            }
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during email verification");
            return StatusCode(500, new ErrorResponse { Message = ex.Message });
        }
    }
}
