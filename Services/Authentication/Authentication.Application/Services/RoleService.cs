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
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IUnitOfWork _unitOfWork;
        public RoleService(
            IRoleRepository roleRepository,
            IUnitOfWork unitOfWork) {
            _roleRepository = roleRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Role> CreateRoleAsync(Role role)
        {
            await _roleRepository.CreateRoleAsync(role);
            await _unitOfWork.SaveChangesAsync();

            return role;
        }

        public async Task<bool> DeleteRoleAsync(int id)
        {
            var result = await _roleRepository.DeleteRoleAsync(id);
            if (!result)
            {
                throw new Exception("Role not found");
            }
            return result;
        }

        public async Task<List<Role>> GetAllRolesAsync()
        {
            var result = await _roleRepository.GetAllRolesAsync();
            return result.ToList();
        }

        public async Task<Role> GetRoleByIdAsync(int id)
        {
            var result = await _roleRepository.GetRoleByIdAsync(id);
            if (result == null)
            {
                throw new Exception("Role not found");
            }
            return result;
        }

        public async Task<Role> UpdateRoleAsync(Role role, int id)
        {
            var result = await _roleRepository.UpdateRoleAsync(role);
            if (result == null)
            {
                throw new Exception("Role not found");
            }
            return result;

        }
    }
}
