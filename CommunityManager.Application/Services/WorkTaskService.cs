using CommunityManager.Application.DTOs.WorkTask;
using CommunityManager.Application.Interfaces;
using CommunityManager.Domain.Entities;
using CommunityManager.Domain.Interfaces;

namespace CommunityManager.Application.Services
{
    public class WorkTaskService(ITaskRepository taskRepository) : IWorkTaskService
    {
        public async Task<WorkTaskResponseDTO> GetWorkTaskByIdAsync(int Id)
        {
            var task = await taskRepository.GetByIdAsync(Id);
            if (task == null) return null!;

            return new WorkTaskResponseDTO
            {
                ActivityId = task.ActivityId,
                Title = task.Title,
                Description = task.Description,
                ScheduledDate = task.ScheduledDate,
                ActivityTypeId = task.ActivityTypeId,
                AssigneeId = task.AssigneeId,
                StatusId = task.StatusId,
                Location = task.Location,
                CostBudget = task.CostBudget
            };
        }

        public async Task<IEnumerable<WorkTaskResponseDTO>> GetAllWorkTasksAsync()
        {
            var tasks = await taskRepository.GetAllAsync();
            return tasks.Select(t => new WorkTaskResponseDTO
            {
                ActivityId = t.ActivityId,
                Title = t.Title,
                Description = t.Description,
                ScheduledDate = t.ScheduledDate,
                ActivityTypeId = t.ActivityTypeId,
                AssigneeId = t.AssigneeId,
                StatusId = t.StatusId,
                Location = t.Location,
                CostBudget = t.CostBudget
            });
        }

        public async Task<WorkTaskCreateDTO> CreateWorkTaskAsync(WorkTaskCreateDTO workTaskCreateDTO, string creatorIdentityId)
        {
            var task = new WorkTask
            {
                Title = workTaskCreateDTO.Title ?? "Nueva Tarea",
                Description = workTaskCreateDTO.Description,
                ScheduledDate = workTaskCreateDTO.ScheduledDate,
                ActivityTypeId = workTaskCreateDTO.ActivityTypeId == 0 ? 3 : workTaskCreateDTO.ActivityTypeId,
                AssigneeId = workTaskCreateDTO.AssigneeId == 0 ? 1 : workTaskCreateDTO.AssigneeId, 
                StatusId = workTaskCreateDTO.StatusId == 0 ? 1 : workTaskCreateDTO.StatusId,
                Location = workTaskCreateDTO.Location ?? "N/A",
                CostBudget = workTaskCreateDTO.CostBudget,
                CreatorIdentityId = creatorIdentityId
            };

            await taskRepository.AddAsync(task);
            return workTaskCreateDTO;
        }

        public async Task<WorkTaskUpdateDTO> UpdateWorkTaskAsync(int Id, WorkTaskUpdateDTO workTaskUpdateDTO)
        {
            var task = await taskRepository.GetByIdAsync(Id);
            if (task == null) throw new KeyNotFoundException($"WorkTask with ID {Id} not found.");

            if (!string.IsNullOrEmpty(workTaskUpdateDTO.Title)) task.Title = workTaskUpdateDTO.Title;
            if (!string.IsNullOrEmpty(workTaskUpdateDTO.Description)) task.Description = workTaskUpdateDTO.Description;
            if (workTaskUpdateDTO.ScheduledDate > DateTime.MinValue) task.ScheduledDate = workTaskUpdateDTO.ScheduledDate;
            if (workTaskUpdateDTO.ActivityTypeId != 0) task.ActivityTypeId = workTaskUpdateDTO.ActivityTypeId;
            if (workTaskUpdateDTO.AssigneeId != 0) task.AssigneeId = workTaskUpdateDTO.AssigneeId;
            if (workTaskUpdateDTO.StatusId != 0) task.StatusId = workTaskUpdateDTO.StatusId;
            if (!string.IsNullOrEmpty(workTaskUpdateDTO.Location)) task.Location = workTaskUpdateDTO.Location;
            if (workTaskUpdateDTO.CostBudget != 0) task.CostBudget = workTaskUpdateDTO.CostBudget;

            await taskRepository.UpdateAsync(task);
            return workTaskUpdateDTO;
        }

        public async Task<bool> DeleteWorkTaskAsync(int Id)
        {
            var task = await taskRepository.GetByIdAsync(Id);
            if (task == null) return false;

            await taskRepository.DeleteAsync(task);
            return true;
        }
    }
}
