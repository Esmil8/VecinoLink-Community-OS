using CommunityManager.Domain.Entities;

namespace CommunityManager.Domain.Interfaces
{
    public interface IRoleRepository : IGenericRepository<Role>
    {
        public Task<Role> GetRoleByNameAsync(string name);
    }
}