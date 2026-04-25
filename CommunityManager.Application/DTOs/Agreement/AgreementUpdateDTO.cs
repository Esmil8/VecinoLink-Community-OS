namespace CommunityManager.Application.DTOs.Agreement
{
    public class AgreementUpdateDTO
    {
        public int MeetingId { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsDone { get; set; } = false;
    }
}
