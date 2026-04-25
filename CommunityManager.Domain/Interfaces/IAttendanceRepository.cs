using CommunityManager.Domain.Entities;

namespace CommunityManager.Domain.Interfaces
{
    public interface IAttendanceRepository : IGenericRepository<Attendance>
    {
        Task<IEnumerable<Attendance>> GetAttendancesByMeetingAsync(int meetingId);
        Task<IEnumerable<Attendance>> GetAttendancesByMemberAsync(int memberId);
        Task<IEnumerable<Attendance>> GetAttendancesByIsPresentAsync(bool isPresent);
        Task<IEnumerable<Attendance>> GetAttendancesByNoteAsync(string note);
    }
}