
using CommunityManager.Domain.Entities;

namespace CommunityManager.Domain.Entities
{
    public class Member
    {
        public int MemberId { get; set; }
        public string Name { get; set;} = string.Empty;
        public string LastName {get; set;} = string.Empty;
        public string NationalId {get; set;} = string.Empty;
        public string Email {get; set;} = string.Empty;
        public string Address {get; set; } = string.Empty;
        public int RoleId {get; set;}
        public Role Role {get; set;} = null!;
        public virtual ICollection<WorkTask> AssignedTasks { get; set; } = [];
    }
}