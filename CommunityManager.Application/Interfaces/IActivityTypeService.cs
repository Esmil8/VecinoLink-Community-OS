using CommunityManager.Application.DTOs.ActivityType;

namespace CommunityManager.Application.Interfaces
{
    public interface IActivityTypeService
    {
        public Task<ActivityTypeResponseDTO> GetActivityTypeByIdAsync(int Id);
        public Task<IEnumerable<ActivityTypeResponseDTO>> GetAllActivityTypesAsync();
        public Task<ActivityTypeCreateDTO> CreateActivityTypeAsync(ActivityTypeCreateDTO activityTypeCreateDTO);
        public Task<ActivityTypeUpdateDTO> UpdateActivityTypeAsync(int Id, ActivityTypeUpdateDTO activityTypeUpdateDTO);
        public Task<bool> DeleteActivityTypeAsync(int Id);
    }
}