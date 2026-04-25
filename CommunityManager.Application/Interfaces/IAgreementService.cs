
using CommunityManager.Application.DTOs.Agreement;

public interface IAgreementService
{
    Task<AgreementResponseDTO> GetAgreementByIdAsync(int Id);
    Task<IEnumerable<AgreementResponseDTO>> GetAllAgreementsAsync();
    Task<AgreementCreateDTO> CreateAgreementAsync(AgreementCreateDTO agreementCreateDTO);
    Task<AgreementUpdateDTO> UpdateAgreementAsync(int Id, AgreementUpdateDTO agreementUpdateDTO);
    Task<bool> DeleteAgreementAsync(int Id);
} 