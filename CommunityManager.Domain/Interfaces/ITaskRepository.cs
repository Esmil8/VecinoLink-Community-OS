using CommunityManager.Domain.Entities;

namespace CommunityManager.Domain.Interfaces
{
    public interface ITaskRepository : IGenericRepository<WorkTask>
    {
        public Task<IEnumerable<WorkTask>> GetTasksByMemberAsync(int memberId);
        public Task<IEnumerable<WorkTask>> GetTasksByStatusAsync(int statusId);
        
    }
}