using CommunityManager.Application.DTOs.Agreement;
using CommunityManager.Application.Interfaces; // <-- interface namespace? The code review showed it was directly in the root or an unknown namespace. Will verify
using CommunityManager.Domain.Entities;
using CommunityManager.Domain.Interfaces;

namespace CommunityManager.Application.Services
{
    public class AgreementService(IAgreementRepository agreementRepository, IMeetingRepository meetingRepository) : IAgreementService
    {
        public async Task<AgreementResponseDTO> GetAgreementByIdAsync(int Id)
        {
            var agreement = await agreementRepository.GetByIdAsync(Id);
            if (agreement == null) return null!;

            var meeting = await meetingRepository.GetByIdAsync(agreement.MeetingId);
            return new AgreementResponseDTO
            {
                AgreementId = agreement.AgreementId,
                MeetingId = agreement.MeetingId,
                MeetingTitle = meeting?.Title ?? "Reunión Desconocida",
                Description = agreement.Description,
                RegistrationDate = agreement.RegistrationDate,
                IsDone = agreement.IsDone
            };
        }

        public async Task<IEnumerable<AgreementResponseDTO>> GetAllAgreementsAsync()
        {
            var agreements = await agreementRepository.GetAllAsync();
            var result = new List<AgreementResponseDTO>();
            
            foreach(var a in agreements)
            {
                var meeting = await meetingRepository.GetByIdAsync(a.MeetingId);
                result.Add(new AgreementResponseDTO {
                    AgreementId = a.AgreementId,
                    MeetingId = a.MeetingId,
                    MeetingTitle = meeting?.Title ?? "Reunión Desconocida",
                    Description = a.Description,
                    RegistrationDate = a.RegistrationDate,
                    IsDone = a.IsDone
                });
            }
            return result;
        }

        public async Task<AgreementCreateDTO> CreateAgreementAsync(AgreementCreateDTO agreementCreateDTO)
        {
            var agreement = new Agreement
            {
                MeetingId = agreementCreateDTO.MeetingId,
                Description = agreementCreateDTO.Description
            };

            await agreementRepository.AddAsync(agreement);
            return agreementCreateDTO;
        }

        public async Task<AgreementUpdateDTO> UpdateAgreementAsync(int Id, AgreementUpdateDTO agreementUpdateDTO)
        {
            var agreement = await agreementRepository.GetByIdAsync(Id);
            if (agreement == null) throw new KeyNotFoundException($"Agreement with ID {Id} not found.");

            if (agreementUpdateDTO.MeetingId != 0) agreement.MeetingId = agreementUpdateDTO.MeetingId;
            if (!string.IsNullOrEmpty(agreementUpdateDTO.Description)) agreement.Description = agreementUpdateDTO.Description;
            agreement.IsDone = agreementUpdateDTO.IsDone;

            await agreementRepository.UpdateAsync(agreement);
            return agreementUpdateDTO;
        }

        public async Task<bool> DeleteAgreementAsync(int Id)
        {
            var agreement = await agreementRepository.GetByIdAsync(Id);
            if (agreement == null) return false;

            await agreementRepository.DeleteAsync(agreement);
            return true;
        }
    }
}
