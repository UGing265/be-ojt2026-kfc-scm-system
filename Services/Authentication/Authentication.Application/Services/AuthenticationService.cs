using Authentication.Application.DTOs.Login;
using Authentication.Application.IRepositories;
using Authentication.Application.IServices;
using Authentication.Application.Validations.Login;
using Authentication.Domain.Entities;
using Org.BouncyCastle.Crypto.Generators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Authentication.Application.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUserRepository _userrepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtService _jwtService;
        private readonly IMailService _mailService;
        private readonly IOtpRepository _otpRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AuthenticationService(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IJwtService jwtService,
            IMailService mailService,
            IOtpRepository otpRepository,
            IUnitOfWork unitOfWork)
        {
            _userrepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtService = jwtService;
            _mailService = mailService;
            _otpRepository = otpRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var validation = new LoginValidation();
            var validationResult = validation.Validate(request);
            if (!validationResult.IsValid)
            {
                var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new Exception($"Validation failed: {errors}");
            }
            //check username/email
            User? user = await _userrepository.GetUserByUsernameAsync(request.EmailOrUsername);
            if (user == null)
            {
                user = await _userrepository.GetUserByEmailAsync(request.EmailOrUsername);
            }
            if (user == null)
            {
                throw new Exception("Invalid username/email or password.");
            }
            if (user.Status != "Active")
            {
                throw new Exception("User account is not active.");
            }

            //check password
            if(!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            {
                throw new Exception("Invalid username/email or password.");
            }

            //generate token
            var token = _jwtService.GenerateToken(user);

            return new LoginResponse
            {
                Token = token,
                Username = user.Username,
                Email = user.Email,
                Fullname = user.Fullname,
                Phone = user.Phone,
                Role = user.Role.Name,
                ExpiresAt = DateTime.UtcNow.AddHours(1) // Set token expiration time (e.g., 1 hour)
            };


        }

        public async Task ResetPasswordAsync(ResetPasswordRequest request)
        {
            var validation = new ResetPasswordValidation();
            var validationResult = validation.Validate(request);
            if (!validationResult.IsValid)
            {
                var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new Exception($"Validation failed: {errors}");
            }

            if (request.NewPassword != request.ConfirmPassword)
            {
                throw new Exception("Passwords do not match. Please try again.");
            }
            User user = await ValidateOtpAndGetUserAsync(request.Email, request.OtpCode);

            user.PasswordHash = _passwordHasher.HashPassword(request.NewPassword);

            await _userrepository.UpdateUserAsync(user);
            await _unitOfWork.SaveChangesAsync();

            string loginUrl = "http://localhost:5001/login";
            await _mailService.SendPasswordChangedMailAsync(request.Email, loginUrl);
        }

        public async Task SendOtpAsync(ForgotPasswordRequest request)
        {
            var user = await _userrepository.GetUserByEmailAsync(request.Email);
            if (user == null)
            {
                throw new Exception("Email not found.");
            }
            string otp = GenerateOtp();
            var utcNow = DateTime.UtcNow;
            var token = new PasswordResetToken
            {
                UserId = user.Id,
                OtpCode = otp,
                CreatedAt = utcNow,
                ExpirationTime = utcNow.AddMinutes(5) // OTP expires in 5 minutes (UTC)
            };
            await _otpRepository.CreateOtpAsync(token);

            // Send OTP via email
            string systemUrl = "http://localhost:5001/reset-password"; // Replace with your actual system URL
            await _mailService.SendOtpMailAsync(request.Email, otp, systemUrl);
        }

        private string GenerateOtp()
        {
            using var rng = RandomNumberGenerator.Create();
            var bytes = new byte[4];
            rng.GetBytes(bytes);
            int code = BitConverter.ToInt32(bytes, 0);
            return Math.Abs(code % 1000000).ToString("D6");
        }
        public async Task<VerifyOtpResponse> VerifyOtpAsync(VerifyOtpRequest request)
        {
            var token = await _otpRepository.GetValidOtpAsync(request.OtpCode);
            if (token == null)
            {
                return new VerifyOtpResponse { Valid = false, Message = "Invalid or expired OTP code." };
            }

            return new VerifyOtpResponse { Valid = true, Message = "OTP verified successfully." };
        }

        private async Task<User> ValidateOtpAndGetUserAsync(string email, string otpCode)
        {
            var user = await _userrepository.GetUserByEmailAsync(email);
            if (user == null)
                throw new Exception("Email not found.");

            var token = await _otpRepository.GetValidTokenAsync(user.Id, otpCode);
            if (token == null)
                throw new Exception("Invalid OTP code.");

            await _otpRepository.MarkAsUsedAsync(token);

            return user;
        }
    }
}
