using CommunityManager.Domain.Entities;

namespace CommunityManager.Domain.Entities
{
    public class Meeting : Activity
    {
        public string Location { get; set; } = string.Empty;
        public ICollection<Attendance> Attendances { get; set; } = [];
        public ICollection<Agreement> Agreements { get; set; } = [];
        
    }
}