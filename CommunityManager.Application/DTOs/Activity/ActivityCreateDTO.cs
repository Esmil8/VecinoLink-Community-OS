

namespace CommunityManager.Application.DTOs.Activity
{

    public class ActivityCreateDTO
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime ScheduledDate { get; set; }
        public int ActivityTypeId { get; set; }
    }    
}