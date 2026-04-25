using CommunityManager.Domain.Entities;

namespace CommunityManager.Domain.Interfaces
{
    public interface IActivityRepository : IGenericRepository<Activity>
    {
        public Task<IEnumerable<Activity>> GetActivitiesByTypeAsync(int activityTypeId);
        public Task<IEnumerable<Activity>> GetActivitiesByTitleAsync(string Title);
        
    }
}