using System;

namespace CommunityManager.Application.DTOs.Agreement
{
    public class AgreementResponseDTO
    {
        public int AgreementId { get; set; }
        public int MeetingId { get; set; }
        public string MeetingTitle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; }
        public bool IsDone { get; set; }
    }
}
