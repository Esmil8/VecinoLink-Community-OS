using System;

namespace CommunityManager.Application.DTOs.Agreement
{
    public class AgreementCreateDTO
    {
        public int MeetingId { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}
