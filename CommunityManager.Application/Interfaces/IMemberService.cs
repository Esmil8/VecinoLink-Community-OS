using CommunityManager.Application.DTOs.Member;

namespace CommunityManager.Application.Interfaces
{
    public interface IMemberService
    {
        Task<MemberResponseDTO> GetMemberByIdAsync(int Id);
        Task<IEnumerable<MemberResponseDTO>> GetAllMembersAsync();
        Task<MemberCreateDTO> CreateMemberAsync(MemberCreateDTO memberCreateDTO);
        Task<MemberUpdateDTO> UpdateMemberAsync(int Id, MemberUpdateDTO memberUpdateDTO);
        Task<bool> DeleteMemberAsync(int Id);
    }
}