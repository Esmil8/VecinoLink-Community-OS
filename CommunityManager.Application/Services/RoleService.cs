using CommunityManager.Application.DTOs.Role;
using CommunityManager.Application.Interfaces;
using CommunityManager.Domain.Entities;
using CommunityManager.Domain.Interfaces;

namespace CommunityManager.Application.Services
{
    public class RoleService(IRoleRepository roleRepository) : IRoleService
    {
        public async Task<RoleResponseDTO> GetRoleByIdAsync(int Id)
        {
            var role = await roleRepository.GetByIdAsync(Id);
            if (role == null) return null!;

            return new RoleResponseDTO
            {
                RoleId = role.RoleId,
                Name = role.Name
            };
        }

        public async Task<IEnumerable<RoleResponseDTO>> GetAllRolesAsync()
        {
            var roles = await roleRepository.GetAllAsync();
            return roles.Select(r => new RoleResponseDTO
            {
                RoleId = r.RoleId,
                Name = r.Name
            });
        }

        public async Task<RoleCreateDTO> CreateRoleAsync(RoleCreateDTO roleCreateDTO)
        {
            var role = new Role
            {
                Name = roleCreateDTO.Name
            };

            await roleRepository.AddAsync(role);
            return roleCreateDTO;
        }

        public async Task<RoleUpdateDTO> UpdateRoleAsync(int Id, RoleUpdateDTO roleUpdateDTO)
        {
            var role = await roleRepository.GetByIdAsync(Id);
            if (role == null) throw new KeyNotFoundException($"Role with ID {Id} not found.");

            role.Name = roleUpdateDTO.Name;

            await roleRepository.UpdateAsync(role);
            return roleUpdateDTO;
        }

        public async Task<bool> DeleteRoleAsync(int Id)
        {
            var role = await roleRepository.GetByIdAsync(Id);
            if (role == null) return false;

            await roleRepository.DeleteAsync(role);
            return true;
        }
    }
}
