
using CommunityManager.Domain.Entities;

namespace CommunityManager.Domain.Interfaces
{
    public interface IMeetingRepository : IGenericRepository<Meeting>
    {
        public Task<IEnumerable<Meeting>> GetMeetingsLocationAsync(string location);
    }
}