using System;

namespace CommunityManager.Application.DTOs.Activity
{
    public class ActivityResponseDTO
    {
        public int ActivityId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime ScheduledDate { get; set; }
        public int ActivityTypeId { get; set; }
    }
}
