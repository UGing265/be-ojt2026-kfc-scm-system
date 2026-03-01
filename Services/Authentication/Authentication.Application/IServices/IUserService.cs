using Authentication.Application.DTOs.User;
using Authentication.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Authentication.Application.IServices
{
    public interface IUserService
    {
        Task<List<GetAllUsersResponse>> GetAllUsersAsync();
        Task<GetUserByIdResponse> GetUserByIdAsync(int id);
        Task<CreateUserResponse> CreateUserAsync(CreateUserRequest user);
        Task<UpdateUserResponse> UpdateUserAsync(UpdateUserRequest user, int id);
        Task<bool> SoftDeleteUserAsync(int id);
        Task<bool> ReactivateUserAsync(int id);
    }
}
