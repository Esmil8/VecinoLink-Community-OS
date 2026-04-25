
namespace CommunityManager.Domain.Entities
{
    public abstract class Activity
    {
        public int ActivityId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime ScheduledDate { get; set; }
        public int ActivityTypeId { get; set; }        
        public ActivityType ActivityType { get; set; } = null!;   
             
    }
}   