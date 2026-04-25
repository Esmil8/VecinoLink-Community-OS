using CommunityManager.Application.DTOs.Activity;

namespace CommunityManager.Application.Interfaces
{
    public interface IActivityService
    {
        Task<ActivityResponseDTO> GetActivityByIdAsync(int Id);
        Task<IEnumerable<ActivityResponseDTO>> GetAllActivitiesAsync();
        Task<ActivityCreateDTO> CreateActivityAsync(ActivityCreateDTO activityCreateDTO);
        Task<ActivityUpdateDTO> UpdateActivityAsync(int Id, ActivityUpdateDTO activityUpdateDTO);
        Task<bool> DeleteActivityAsync(int Id);
    }
}