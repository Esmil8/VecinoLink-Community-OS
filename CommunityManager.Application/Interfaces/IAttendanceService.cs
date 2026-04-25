using CommunityManager.Application.DTOs.Attendance;


namespace CommunityManager.Application.Interfaces
{
    public interface IAttendanceService
    {
        Task<AttendanceResponseDTO> GetAttendanceByIdAsync(int Id);
        Task<IEnumerable<AttendanceResponseDTO>> GetAllAttendancesAsync();
        Task<AttendanceCreateDTO> CreateAttendanceAsync(AttendanceCreateDTO attendanceCreateDTO);
        Task<AttendanceUpdateDTO> UpdateAttendanceAsync(int Id, AttendanceUpdateDTO attendanceUpdateDTO);
        Task<bool> DeleteAttendanceAsync(int Id);
    }
}