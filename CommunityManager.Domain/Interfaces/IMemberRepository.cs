using CommunityManager.Domain.Entities;

namespace CommunityManager.Domain.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<IEnumerable<Member>> GetMembersByRoleAsync(int roleId);
        Task<IEnumerable<Member>> GetMembersByNationalIdAsync(string nationalId);
        Task<IEnumerable<Member>> GetMembersByEmailAsync(string email);
        Task<IEnumerable<Member>> GetMembersByAddressAsync(string address);
        Task<IEnumerable<Member>> GetMembersByPhoneAsync(string phone);
    }
}