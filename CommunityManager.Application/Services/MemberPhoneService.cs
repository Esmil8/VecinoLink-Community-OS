using CommunityManager.Application.DTOs.MemberPhone;
using CommunityManager.Application.Interfaces;
using CommunityManager.Domain.Entities;
using CommunityManager.Domain.Interfaces;

namespace CommunityManager.Application.Services
{
    public class MemberPhoneService(IMemberPhoneRepository memberPhoneRepository) : IMemberPhoneService
    {
        public async Task<MemberPhoneResponseDTO> GetMemberPhoneByIdAsync(int Id)
        {
            var memberPhone = await memberPhoneRepository.GetByIdAsync(Id);
            if (memberPhone == null) return null!;

            return new MemberPhoneResponseDTO
            {
                MemberPhoneId = memberPhone.MemberPhoneId,
                MemberId = memberPhone.MemberId,
                PhoneTypeId = memberPhone.PhoneTypeId,
                PhoneNumber = memberPhone.PhoneNumber
            };
        }

        public async Task<IEnumerable<MemberPhoneResponseDTO>> GetAllMemberPhonesAsync()
        {
            var phones = await memberPhoneRepository.GetAllAsync();
            return phones.Select(p => new MemberPhoneResponseDTO
            {
                MemberPhoneId = p.MemberPhoneId,
                MemberId = p.MemberId,
                PhoneTypeId = p.PhoneTypeId,
                PhoneNumber = p.PhoneNumber
            });
        }

        public async Task<MemberPhoneCreateDTO> CreateMemberPhoneAsync(MemberPhoneCreateDTO memberPhoneCreateDTO)
        {
            var memberPhone = new MemberPhone
            {
                MemberId = memberPhoneCreateDTO.MemberId,
                PhoneTypeId = memberPhoneCreateDTO.PhoneTypeId,
                PhoneNumber = memberPhoneCreateDTO.PhoneNumber
            };

            await memberPhoneRepository.AddAsync(memberPhone);
            return memberPhoneCreateDTO;
        }

        public async Task<MemberPhoneUpdateDTO> UpdateMemberPhoneAsync(int Id, MemberPhoneUpdateDTO memberPhoneUpdateDTO)
        {
            var memberPhone = await memberPhoneRepository.GetByIdAsync(Id);
            if (memberPhone == null) throw new KeyNotFoundException($"MemberPhone with ID {Id} not found.");

            memberPhone.MemberId = memberPhoneUpdateDTO.MemberId;
            memberPhone.PhoneTypeId = memberPhoneUpdateDTO.PhoneTypeId;
            memberPhone.PhoneNumber = memberPhoneUpdateDTO.PhoneNumber;

            await memberPhoneRepository.UpdateAsync(memberPhone);
            return memberPhoneUpdateDTO;
        }

        public async Task<bool> DeleteMemberPhoneAsync(int Id)
        {
            var memberPhone = await memberPhoneRepository.GetByIdAsync(Id);
            if (memberPhone == null) return false;

            await memberPhoneRepository.DeleteAsync(memberPhone);
            return true;
        }
    }
}
