using Authentication.Application.DTOs.Common;
using Authentication.Application.DTOs.User;
using Authentication.Application.IRepositories;
using Authentication.Application.IServices;
using Authentication.Application.Validations.User;
using Authentication.Domain.Entities;
using Microsoft.Extensions.Logging;
using Org.BouncyCastle.Asn1.Ocsp;

namespace Authentication.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userrepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UserService> _logger;

        public UserService(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IUnitOfWork unitOfWork,
            ILogger<UserService> logger)
        {
            _userrepository = userRepository;
            _passwordHasher = passwordHasher;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }
        public async Task<CreateUserResponse> CreateUserAsync(CreateUserRequest request)
        {
            var validation = new CreateUserValidation();
            var validationResult = validation.Validate(request);
            if (!validationResult.IsValid)
            {
                var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new ArgumentException($"Validation failed: {errors}");
            }
            // Check if email already exists
            var existingEmail = await _userrepository.CheckExistEmailAsync(request.Email);
            if (existingEmail != null)
            {
                throw new InvalidOperationException($"Email/Username already exists");
            }
            
            // Check if username already exists
            var existingUsername = await _userrepository.CheckExistUsernameAsync(request.Username);
            if (existingUsername != null)
            {
                throw new InvalidOperationException($"Email/Username already exists");
            }

            var user =new User
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = _passwordHasher.HashPassword(request.Password),
                Fullname = request.Fullname,
                Phone = request.Phone,
                RoleId =  2,
                Status = "Active",
                CreatedAt = DateTime.UtcNow
            };

            //save using repository
            await _userrepository.CreateUserAsync(user);
            await _unitOfWork.SaveChangesAsync();

            //get role name since "user.Role.Name" doesnt work
            var roleRepository = _unitOfWork.RoleRepository;
            var role = await roleRepository.GetRoleByIdAsync(user.RoleId);

            return new CreateUserResponse
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Fullname = user.Fullname,
                Phone = user.Phone,
                Role = role.Name ?? "unknown"
            };

        }
        public async Task<UpdateUserResponse> UpdateUserAsync(UpdateUserRequest request, int id)
        {
            var validation = new UpdateUserValidation();
            var validationResult = validation.Validate(request);
            if (!validationResult.IsValid)
            {
                var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new ArgumentException($"Validation failed: {errors}");
            }


            var user = await _userrepository.GetUserByIdAsync(id);
            if(user == null)
            {
                throw new Exception("User not found");
            }

            //update user properties
            user.Email = request.Email;
            user.Fullname = request.Fullname;
            user.Phone = request.Phone;

            await _userrepository.UpdateUserAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return new UpdateUserResponse
            {
                Username = user.Username,
                Email = user.Email,
                Fullname = user.Fullname,
                Phone = user.Phone,
                Role = user.Role.Name
            };

        }
        public async Task<PagedResponse<GetAllUsersResponse>> GetUsersPaginatedAsync(int pageIndex, int pageSize)
        {
            var (users, totalCount) = await _userrepository.GetUsersPaginatedAsync(pageIndex, pageSize);

            var mappedUsers = users.Select(user => new GetAllUsersResponse
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Fullname = user.Fullname,
                Phone = user.Phone,
                Role = user.Role.Name,
                Status = user.Status
            }).ToList();

            return new PagedResponse<GetAllUsersResponse>
            {
                Data = mappedUsers,
                PageIndex = pageIndex,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<GetUserByIdResponse> GetUserByIdAsync(int id)
        {
            var user = await _userrepository.GetUserByIdAsync(id);

            if(user == null)
            {
                throw new Exception("User not found");
            }

            return new GetUserByIdResponse
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Fullname = user.Fullname,
                Phone = user.Phone,
                Role = user.Role.Name,
                Status = user.Status,
                CreatedAt = user.CreatedAt
            };
        }

        public async Task<bool> ReactivateUserAsync(int id)
        {
            var result = await _userrepository.ReactivateUserAsync(id);

            if(result)
            {
                await _unitOfWork.SaveChangesAsync();
            }

            return result;
        }

        public async Task<bool> SoftDeleteUserAsync(int id)
        {
            var result = await _userrepository.SoftDeleteUserAsync(id);
            if(result)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
        }

        public async Task<User> UpdateUserPasswordAsync(UpdateUserPasswordRequest user, int id)
        {
            var existingUser = await _userrepository.GetUserByIdAsync(id);
            if (existingUser == null)
            {
                throw new Exception("User not found");
            }

            //check current password
            if (!_passwordHasher.VerifyPassword(existingUser.PasswordHash, user.CurrentPassword))
            {
                throw new Exception("Current password is incorrect");
            }

            //update password
            existingUser.PasswordHash = _passwordHasher.HashPassword(user.NewPassword);

            await _userrepository.UpdateUserAsync(existingUser);
            await _unitOfWork.SaveChangesAsync();

            return existingUser;

        }

        public async Task<User> UpdateUserForAdminAsync(UpdateUserForAdminRequest request, int id)
        {
            var user = await _userrepository.GetUserByIdAsync(id);
            if (user == null)
            {
                throw new Exception("User not found");
            }

            //update user properties
            user.RoleId = request.RoleId;

            await _userrepository.UpdateUserAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return user;
        }
    }
}
