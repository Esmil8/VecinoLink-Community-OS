using CommunityManager.Application.DTOs.MemberPhone;

namespace CommunityManager.Application.Interfaces
{
    public interface IMemberPhoneService
    {
        Task<MemberPhoneResponseDTO> GetMemberPhoneByIdAsync(int Id);
        Task<IEnumerable<MemberPhoneResponseDTO>> GetAllMemberPhonesAsync();
        Task<MemberPhoneCreateDTO> CreateMemberPhoneAsync(MemberPhoneCreateDTO memberPhoneCreateDTO);
        Task<MemberPhoneUpdateDTO> UpdateMemberPhoneAsync(int Id, MemberPhoneUpdateDTO memberPhoneUpdateDTO);
        Task<bool> DeleteMemberPhoneAsync(int Id);
    }
}