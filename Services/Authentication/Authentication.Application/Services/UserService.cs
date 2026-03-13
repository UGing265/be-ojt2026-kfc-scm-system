using Authentication.Application.DTOs.Common;
using Authentication.Application.DTOs.User;
using Authentication.Application.IRepositories;
using Authentication.Application.IServices;
using Authentication.Domain.Common.Constants;
using Authentication.Domain.Entities;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;

namespace Authentication.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userrepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UserService> _logger;
        private readonly IMailService _mailService;
        public UserService(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IUnitOfWork unitOfWork,
            IMailService mailService,
            ILogger<UserService> logger)
        {
            _userrepository = userRepository;
            _passwordHasher = passwordHasher;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mailService = mailService;
        }

        public async Task<CreateUserResponse> CreateUserAsync(CreateUserRequest request)
        {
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

            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = _passwordHasher.HashPassword(request.Password),
                Fullname = request.Fullname,
                Phone = request.Phone,
                RoleId = request.RoleId,
                Status = UserStatus.Active.ToString(),
                CreatedAt = DateTime.UtcNow,
                isActiveMail = true,
                ManagerId = null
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
            //change to this when push irl

        //public async Task<CreateUserResponse> CreateUserAsync(CreateUserRequest request)
        //{
        //    // Check if email already exists
        //    var existingEmail = await _userrepository.CheckExistEmailAsync(request.Email);
        //    if (existingEmail != null)
        //    {
        //        throw new InvalidOperationException($"Email/Username already exists");
        //    }

        //    // Check if username already exists
        //    var existingUsername = await _userrepository.CheckExistUsernameAsync(request.Username);
        //    if (existingUsername != null)
        //    {
        //        throw new InvalidOperationException($"Email/Username already exists");
        //    }

        //    var user = new User
        //    {
        //        Username = request.Username,
        //        Email = request.Email,
        //        PasswordHash = _passwordHasher.HashPassword(request.Password),
        //        Fullname = request.Fullname,
        //        Phone = request.Phone,
        //        RoleId = request.RoleId,
        //        Status = UserStatus.Pending.ToString(),
        //        CreatedAt = DateTime.UtcNow,
        //        isActiveMail = false,
        //        ManagerId = null
        //    };

        //    //save using repository
        //    await _userrepository.CreateUserAsync(user);
        //    await _unitOfWork.SaveChangesAsync();
        //    await SendEmailVerificationAsync(request.Email);

        //    //get role name since "user.Role.Name" doesnt work
        //    var roleRepository = _unitOfWork.RoleRepository;
        //    var role = await roleRepository.GetRoleByIdAsync(user.RoleId);

        //    return new CreateUserResponse
        //    {
        //        Id = user.Id,
        //        Username = user.Username,
        //        Email = user.Email,
        //        Fullname = user.Fullname,
        //        Phone = user.Phone,
        //        Role = role.Name ?? "unknown"
        //    };

        //}
        public async Task<UpdateUserResponse> UpdateUserAsync(UpdateUserRequest request, int id)
        {
            var user = await _userrepository.GetUserByIdAsync(id);
            if (user == null)
            {
                throw new Exception("User not found");
            }

            //update user properties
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
                Role = user.Role.Name,
                ManagerId = user.ManagerId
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
                Status = user.Status ?? "Unknown",
                isActiveEmail = user.isActiveMail,
                ManagerId = user.ManagerId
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

            if (user == null)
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
                Status = user.Status ?? "Unknown",
                CreatedAt = user.CreatedAt,
                managerId = user.ManagerId
            };
        }

        public async Task<bool> ReactivateUserAsync(int id)
        {
            var result = await _userrepository.ReactivateUserAsync(id);

            if (result)
            {
                await _unitOfWork.SaveChangesAsync();
            }

            return result;
        }

        public async Task<bool> SoftDeleteUserAsync(int id)
        {
            var result = await _userrepository.SoftDeleteUserAsync(id);
            if (result)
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

        public async Task AssignManagerIdAsync(int staffId, int managerId)
        {
            if(staffId == managerId)
            {
                throw new Exception("A user cannot be their own manager.");
            }

            var staff = await _userrepository.GetUserByIdAsync(staffId);
            if(staff == null)
            {
                throw new Exception("Staff user not found.");
            }

            var manager = await _userrepository.GetUserByIdAsync(managerId);
            if (manager == null)
            {
                throw new Exception("Manager user not found");
            }

            //map Role.name -> registerrole
            if(!Enum.TryParse<RegisterRole>(manager.Role.Name, out var managerRole))
            {
                throw new Exception($"Unknown role '{manager.Role.Name}' for manager.");
            }

            //the user with the right role that allow to use this func
            var allowRole = new[]
            {
                RegisterRole.Manager,
                RegisterRole.Administrator
            };

            if(!allowRole.Contains(managerRole))
            {
                throw new Exception("Selected user does not have permission to manage staff.");

            }

            staff.ManagerId = managerId;

            await _userrepository.UpdateUserAsync(staff);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UnAssignManagerAsync(int staffId, int requestUserId, string requestUserName)
        {
            var staff = await _userrepository.GetUserByIdAsync(staffId);
            if (staff == null)
            {
                throw new Exception("Staff user not found.");
            }

            if (staff.ManagerId == null)
            {
                throw new InvalidOperationException("This staff does not have a manager assigned.");
            }

            if (!Enum.TryParse<RegisterRole>(requestUserName, out var requestRole))
            {
                throw new Exception($"Unknown role '{requestUserName}'.");
            }

            var isAdmin = requestRole == RegisterRole.Administrator;
            var isManager = requestRole == RegisterRole.Manager;

            if (!isAdmin && !isManager)
            {
                throw new InvalidOperationException("You do not have permission to unassign managers.");
            }

            if (isManager && staff.ManagerId != requestUserId)
            {
                throw new InvalidOperationException("You can only unassign staff that you manage.");
            }

            staff.ManagerId = null;

            await _userrepository.UpdateUserAsync(staff);
            await _unitOfWork.SaveChangesAsync();

        }



        //misc
        private async Task SendEmailVerificationAsync(string email)
        {
            var user = await _userrepository.GetUserByEmailAsync(email);
            if (user == null)
                throw new Exception("Email not found");

            if (user.isActiveMail == true)
                throw new Exception("Email is already verified");

            string otp = GenerateOtp(); // You need to add this method
            var utcNow = DateTime.UtcNow;
            var token = new EmailVerificationToken
            {
                UserId = user.Id,
                OtpCode = otp,
                CreatedAt = utcNow,
                ExpirationTime = utcNow.AddMinutes(5),
            };

            await _unitOfWork.EmailVerificationRepository.CreateTokenAsync(token);

            string systemUrl = "http://localhost:5001/verify-email";
            await _mailService.SendEmailVerificationMailAsync(email, otp, systemUrl);
        }
        private string GenerateOtp()
        {
            using var rng = RandomNumberGenerator.Create();
            var bytes = new byte[4];
            rng.GetBytes(bytes);
            int code = BitConverter.ToInt32(bytes, 0);
            return Math.Abs(code % 1000000).ToString("D6");
        }
    }
}
