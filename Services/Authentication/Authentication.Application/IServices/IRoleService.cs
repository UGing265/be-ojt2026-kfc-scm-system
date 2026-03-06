using Authentication.Application.DTOs.Roles;
using Authentication.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Authentication.Application.IServices
{
    public interface IRoleService
    {
        Task<List<Role>> GetAllRolesAsync();
        Task<Role> GetRoleByIdAsync(int id);
        Task<CreateRoleResponse> CreateRoleAsync(CreateRoleRequest role);
        Task<UpdateRoleResponse> UpdateRoleAsync(UpdateRoleRequest role, int id);
        Task<bool> DeleteRoleAsync(int id);
    }
}
