using CommunityManager.Domain.Entities;

namespace CommunityManager.Domain.Interfaces
{
    public interface IActivityTypeRepository : IGenericRepository<ActivityType>
    {
        public Task<ActivityType> GetActivityTypeByNameAsync(string name);
    }
}