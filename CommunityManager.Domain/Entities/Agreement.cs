namespace CommunityManager.Domain.Entities
{
    public class Agreement
    {
        public int AgreementId { get; set; }
        public int MeetingId { get; set; }
        public Meeting Meeting { get; set; } = null!;
        public string Description { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; } = DateTime.Now;
        public bool IsDone { get; set; } = false;
    }
}