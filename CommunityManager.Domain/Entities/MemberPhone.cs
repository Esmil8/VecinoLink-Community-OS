
using CommunityManager.Domain.Entities;

namespace CommunityManager.Domain.Entities
{
    public class MemberPhone
    {
        public int MemberPhoneId { get; set; }
        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;
        public int PhoneTypeId { get; set; }
        public PhoneType PhoneType { get; set; } = null!;
        public string PhoneNumber { get; set; } = string.Empty;
    }
}