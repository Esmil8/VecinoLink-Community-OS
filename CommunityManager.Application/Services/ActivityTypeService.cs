using CommunityManager.Application.DTOs.ActivityType;
using CommunityManager.Application.Interfaces;
using CommunityManager.Domain.Entities;
using CommunityManager.Domain.Interfaces;

namespace CommunityManager.Application.Services
{
    public class ActivityTypeService(IActivityTypeRepository activityTypeRepository) : IActivityTypeService
    {
        public async Task<ActivityTypeResponseDTO> GetActivityTypeByIdAsync(int Id)
        {
            var activityType = await activityTypeRepository.GetByIdAsync(Id);
            if (activityType == null) return null!;

            return new ActivityTypeResponseDTO
            {
                ActivityTypeId = activityType.ActivityTypeId,
                Name = activityType.Name,
                Description = activityType.Description ?? string.Empty
            };
        }

        public async Task<IEnumerable<ActivityTypeResponseDTO>> GetAllActivityTypesAsync()
        {
            var activityTypes = await activityTypeRepository.GetAllAsync();
            return activityTypes.Select(at => new ActivityTypeResponseDTO
            {
                ActivityTypeId = at.ActivityTypeId,
                Name = at.Name,
                Description = at.Description ?? string.Empty
            });
        }

        public async Task<ActivityTypeCreateDTO> CreateActivityTypeAsync(ActivityTypeCreateDTO activityTypeCreateDTO)
        {
            var activityType = new ActivityType
            {
                Name = activityTypeCreateDTO.Name,
                Description = activityTypeCreateDTO.Description
            };
            
            await activityTypeRepository.AddAsync(activityType);
            return activityTypeCreateDTO;
        }

        public async Task<ActivityTypeUpdateDTO> UpdateActivityTypeAsync(int Id, ActivityTypeUpdateDTO activityTypeUpdateDTO)
        {
            var activityType = await activityTypeRepository.GetByIdAsync(Id);
            if (activityType == null) throw new KeyNotFoundException($"ActivityType with ID {Id} not found.");

            activityType.Name = activityTypeUpdateDTO.Name;
            activityType.Description = activityTypeUpdateDTO.Description;

            await activityTypeRepository.UpdateAsync(activityType);
            return activityTypeUpdateDTO;
        }

        public async Task<bool> DeleteActivityTypeAsync(int Id)
        {
            var activityType = await activityTypeRepository.GetByIdAsync(Id);
            if (activityType == null) return false;

            await activityTypeRepository.DeleteAsync(activityType);
            return true;
        }
    }
}
