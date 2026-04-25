using CommunityManager.Application.DTOs.Member;
using CommunityManager.Application.Interfaces;
using CommunityManager.Domain.Entities;
using CommunityManager.Domain.Interfaces;

namespace CommunityManager.Application.Services
{
    public class MemberService(IMemberRepository memberRepository) : IMemberService
    {
        public async Task<MemberResponseDTO> GetMemberByIdAsync(int Id)
        {
            var member = await memberRepository.GetByIdAsync(Id);
            if (member == null) return null!;

            return new MemberResponseDTO
            {
                MemberId = member.MemberId,
                Name = member.Name,
                LastName = member.LastName,
                NationalId = member.NationalId,
                Email = member.Email,
                Address = member.Address,
                RoleId = member.RoleId
            };
        }

        public async Task<IEnumerable<MemberResponseDTO>> GetAllMembersAsync()
        {
            var members = await memberRepository.GetAllAsync();
            return members.Select(m => new MemberResponseDTO
            {
                MemberId = m.MemberId,
                Name = m.Name,
                LastName = m.LastName,
                NationalId = m.NationalId,
                Email = m.Email,
                Address = m.Address,
                RoleId = m.RoleId
            });
        }

        public async Task<MemberCreateDTO> CreateMemberAsync(MemberCreateDTO memberCreateDTO)
        {
            var member = new Member
            {
                Name = memberCreateDTO.Name,
                LastName = memberCreateDTO.LastName,
                NationalId = memberCreateDTO.NationalId,
                Email = memberCreateDTO.Email,
                Address = memberCreateDTO.Address,
                RoleId = memberCreateDTO.RoleId
            };

            await memberRepository.AddAsync(member);
            return memberCreateDTO;
        }

        public async Task<MemberUpdateDTO> UpdateMemberAsync(int Id, MemberUpdateDTO memberUpdateDTO)
        {
            var member = await memberRepository.GetByIdAsync(Id);
            if (member == null) throw new KeyNotFoundException($"Member with ID {Id} not found.");

            member.Name = memberUpdateDTO.Name;
            member.LastName = memberUpdateDTO.LastName;
            member.NationalId = memberUpdateDTO.NationalId;
            member.Email = memberUpdateDTO.Email;
            member.Address = memberUpdateDTO.Address;
            member.RoleId = memberUpdateDTO.RoleId;

            await memberRepository.UpdateAsync(member);
            return memberUpdateDTO;
        }

        public async Task<bool> DeleteMemberAsync(int Id)
        {
            var member = await memberRepository.GetByIdAsync(Id);
            if (member == null) return false;

            await memberRepository.DeleteAsync(member);
            return true;
        }
    }
}
