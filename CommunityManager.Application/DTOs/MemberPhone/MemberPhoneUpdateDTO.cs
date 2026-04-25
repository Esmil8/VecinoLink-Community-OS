namespace CommunityManager.Application.DTOs.MemberPhone
{
    public class MemberPhoneUpdateDTO
    {
        public int MemberId { get; set; }
        public int PhoneTypeId { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
    }
}
