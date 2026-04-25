using CommunityManager.Application.DTOs.Status;

namespace CommunityManager.Application.Interfaces
{
    public interface IStatusService
    {
        Task<StatusResponseDTO> GetStatusByIdAsync(int Id);
        Task<IEnumerable<StatusResponseDTO>> GetAllStatusesAsync();
        Task<StatusCreateDTO> CreateStatusAsync(StatusCreateDTO statusCreateDTO);
        Task<StatusUpdateDTO> UpdateStatusAsync(int Id, StatusUpdateDTO statusUpdateDTO);
        Task<bool> DeleteStatusAsync(int Id);
    }
}
