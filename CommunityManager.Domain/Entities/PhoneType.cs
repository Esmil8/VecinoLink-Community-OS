
namespace CommunityManager.Domain.Entities
{
    public class PhoneType
    {
        public int PhoneTypeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public virtual ICollection<MemberPhone> MemberPhones { get; set; } = [];
    }
}