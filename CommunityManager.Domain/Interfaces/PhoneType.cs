
using CommunityManager.Domain.Entities;


namespace CommunityManager.Domain.Interfaces
{
    public interface IPhoneTypeRepository : IGenericRepository<PhoneType>
    {
        public Task<PhoneType> GetPhoneTypeByNameAsync(string name);
    }
}