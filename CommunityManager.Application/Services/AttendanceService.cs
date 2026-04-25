using CommunityManager.Application.DTOs.Attendance;
using CommunityManager.Application.Interfaces;
using CommunityManager.Domain.Entities;
using CommunityManager.Domain.Interfaces;

namespace CommunityManager.Application.Services
{
    public class AttendanceService(IAttendanceRepository attendanceRepository) : IAttendanceService
    {
        public async Task<AttendanceResponseDTO> GetAttendanceByIdAsync(int Id)
        {
            var attendance = await attendanceRepository.GetByIdAsync(Id);
            if (attendance == null) return null!;

            return new AttendanceResponseDTO
            {
                MeetingId = attendance.MeetingId,
                MemberId = attendance.MemberId,
                IsPresent = attendance.IsPresent,
                Note = attendance.Note
            };
        }

        public async Task<IEnumerable<AttendanceResponseDTO>> GetAllAttendancesAsync()
        {
            var attendances = await attendanceRepository.GetAllAsync();
            return attendances.Select(a => new AttendanceResponseDTO
            {
                MeetingId = a.MeetingId,
                MemberId = a.MemberId,
                IsPresent = a.IsPresent,
                Note = a.Note
            });
        }

        public async Task<AttendanceCreateDTO> CreateAttendanceAsync(AttendanceCreateDTO attendanceCreateDTO)
        {
            var attendance = new Attendance
            {
                MeetingId = attendanceCreateDTO.MeetingId,
                MemberId = attendanceCreateDTO.MemberId,
                IsPresent = attendanceCreateDTO.IsPresent,
                Note = attendanceCreateDTO.Note
            };

            await attendanceRepository.AddAsync(attendance);
            return attendanceCreateDTO;
        }

        public async Task<AttendanceUpdateDTO> UpdateAttendanceAsync(int Id, AttendanceUpdateDTO attendanceUpdateDTO)
        {
            var attendance = await attendanceRepository.GetByIdAsync(Id);
            if (attendance == null) throw new KeyNotFoundException($"Attendance not found.");

            attendance.MeetingId = attendanceUpdateDTO.MeetingId;
            attendance.MemberId = attendanceUpdateDTO.MemberId;
            attendance.IsPresent = attendanceUpdateDTO.IsPresent;
            attendance.Note = attendanceUpdateDTO.Note;

            await attendanceRepository.UpdateAsync(attendance);
            return attendanceUpdateDTO;
        }

        public async Task<bool> DeleteAttendanceAsync(int Id)
        {
            var attendance = await attendanceRepository.GetByIdAsync(Id);
            if (attendance == null) return false;

            await attendanceRepository.DeleteAsync(attendance);
            return true;
        }
    }
}
