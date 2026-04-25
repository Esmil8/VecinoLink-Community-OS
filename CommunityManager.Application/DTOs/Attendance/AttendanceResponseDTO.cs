using System;

namespace CommunityManager.Application.DTOs.Attendance
{
    public class AttendanceResponseDTO
    {
        public int MeetingId { get; set; }
        public int MemberId { get; set; }
        public bool IsPresent { get; set; }
        public string Note { get; set; } = string.Empty;
    }
}
