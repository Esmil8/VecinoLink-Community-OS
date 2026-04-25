using System;

namespace CommunityManager.Application.DTOs.Meeting
{
    public class AttendeeResponseDTO
    {
        public string MemberName { get; set; } = string.Empty;
        public DateTime CheckInTime { get; set; }
    }
}
