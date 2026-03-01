using Authentication.Application.DTOs.Login;
using Authentication.Application.IRepositories;
using Authentication.Application.IServices;
using Authentication.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Authentication.Application.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private IUserRepository _userrepository;
        private IPasswordHasher _passwordHasher;
        private IJwtService _jwtService;

        public AuthenticationService(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IJwtService jwtService)
        {
            _userrepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtService = jwtService;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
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
    }
}
