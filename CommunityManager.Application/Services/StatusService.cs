using CommunityManager.Application.DTOs.Status;
using CommunityManager.Application.Interfaces;
using CommunityManager.Domain.Entities;
using CommunityManager.Domain.Interfaces;

namespace CommunityManager.Application.Services
{
    public class StatusService(IStatusRepository statusRepository) : IStatusService
    {
        public async Task<StatusResponseDTO> GetStatusByIdAsync(int Id)
        {
            var status = await statusRepository.GetByIdAsync(Id);
            if (status == null) return null!;

            return new StatusResponseDTO
            {
                StatusId = status.StatusId,
                Name = status.Name
            };
        }

        public async Task<IEnumerable<StatusResponseDTO>> GetAllStatusesAsync()
        {
            var statuses = await statusRepository.GetAllAsync();
            return statuses.Select(s => new StatusResponseDTO
            {
                StatusId = s.StatusId,
                Name = s.Name
            });
        }

        public async Task<StatusCreateDTO> CreateStatusAsync(StatusCreateDTO statusCreateDTO)
        {
            var status = new Status
            {
                Name = statusCreateDTO.Name
            };

            await statusRepository.AddAsync(status);
            return statusCreateDTO;
        }

        public async Task<StatusUpdateDTO> UpdateStatusAsync(int Id, StatusUpdateDTO statusUpdateDTO)
        {
            var status = await statusRepository.GetByIdAsync(Id);
            if (status == null) throw new KeyNotFoundException($"Status with ID {Id} not found.");

            status.Name = statusUpdateDTO.Name;

            await statusRepository.UpdateAsync(status);
            return statusUpdateDTO;
        }

        public async Task<bool> DeleteStatusAsync(int Id)
        {
            var status = await statusRepository.GetByIdAsync(Id);
            if (status == null) return false;

            await statusRepository.DeleteAsync(status);
            return true;
        }
    }
}
