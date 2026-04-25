
namespace CommunityManager.Domain.Entities
{
    public class Attendance
    {
        public int MeetingId { get; set; }
        public Meeting Meeting { get; set; } = null!;
        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;
        public bool IsPresent { get; set; }
        public string Note { get; set; } = string.Empty;
    }
}