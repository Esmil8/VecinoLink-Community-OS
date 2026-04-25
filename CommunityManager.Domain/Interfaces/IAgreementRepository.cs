using CommunityManager.Domain.Entities;

namespace CommunityManager.Domain.Interfaces
{
    public interface IAgreementRepository : IGenericRepository<Agreement>
    {
        Task<IEnumerable<Agreement>> GetAgreementsByMeetingAsync(int meetingId);
        Task<IEnumerable<Agreement>> GetAgreementsByDescriptionAsync(string description);
    }
}