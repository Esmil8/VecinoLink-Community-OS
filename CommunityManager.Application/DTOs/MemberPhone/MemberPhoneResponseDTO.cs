

namespace CommunityManager.Application.DTOs.MemberPhone
{
    public class MemberPhoneResponseDTO
    {
        public int MemberPhoneId { get; set; }
        public int MemberId { get; set; }
        public int PhoneTypeId { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
    }
}
