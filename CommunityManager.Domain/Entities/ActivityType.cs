
namespace CommunityManager.Domain.Entities
{
    public class ActivityType
    {
        public int ActivityTypeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public virtual ICollection<Activity> Activities { get; set; } = [];
    }
}