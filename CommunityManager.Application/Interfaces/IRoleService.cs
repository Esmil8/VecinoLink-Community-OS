using CommunityManager.Application.DTOs.Role;

namespace CommunityManager.Application.Interfaces
{
    public interface IRoleService
    {
        Task<RoleResponseDTO> GetRoleByIdAsync(int Id);
        Task<IEnumerable<RoleResponseDTO>> GetAllRolesAsync();
        Task<RoleCreateDTO> CreateRoleAsync(RoleCreateDTO roleCreateDTO);
        Task<RoleUpdateDTO> UpdateRoleAsync(int Id, RoleUpdateDTO roleUpdateDTO);
        Task<bool> DeleteRoleAsync(int Id);
    }
}
