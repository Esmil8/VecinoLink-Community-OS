using CommunityManager.Domain.Entities;

namespace CommunityManager.Domain.Interfaces
{
    public interface IMemberPhoneRepository : IGenericRepository<MemberPhone>
    {
        public Task<IEnumerable<MemberPhone>> GetMemberPhonesByMemberAsync(int memberId);
        public Task<IEnumerable<MemberPhone>> GetMemberPhonesByPhoneTypeAsync(int phoneTypeId);
        public Task<IEnumerable<MemberPhone>> GetMemberPhonesByPhoneNumberAsync(string phoneNumber);
    }
}