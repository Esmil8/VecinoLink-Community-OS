using CommunityManager.Application.DTOs.WorkTask;

namespace CommunityManager.Application.Interfaces
{
    public interface IWorkTaskService
    {
        Task<WorkTaskResponseDTO> GetWorkTaskByIdAsync(int Id);
        Task<IEnumerable<WorkTaskResponseDTO>> GetAllWorkTasksAsync();
        Task<WorkTaskCreateDTO> CreateWorkTaskAsync(WorkTaskCreateDTO workTaskCreateDTO, string creatorIdentityId);
        Task<WorkTaskUpdateDTO> UpdateWorkTaskAsync(int Id, WorkTaskUpdateDTO workTaskUpdateDTO);
        Task<bool> DeleteWorkTaskAsync(int Id);
    }
}
