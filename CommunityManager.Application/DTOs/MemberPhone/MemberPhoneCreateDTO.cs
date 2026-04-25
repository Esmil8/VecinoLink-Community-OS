using System;

namespace CommunityManager.Application.DTOs.MemberPhone
{
    public class MemberPhoneCreateDTO
    {
        public int MemberId { get; set; }
        public int PhoneTypeId { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
    }
}
