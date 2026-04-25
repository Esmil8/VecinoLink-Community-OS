using CommunityManager.Domain.Entities;


namespace CommunityManager.Domain.Interfaces
{
    public interface IStatusRepository : IGenericRepository<Status>
    {
        public Task<Status> GetStatusByNameAsync(string name);
    }
}