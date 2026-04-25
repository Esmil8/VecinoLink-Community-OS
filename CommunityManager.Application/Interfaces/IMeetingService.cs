
using CommunityManager.Application.DTOs.Meeting;

namespace CommunityManager.Application.Interfaces
{
    public interface IMeetingService
    {
        Task<MeetingResponseDTO> GetMeetingByIdAsync(int Id);
        Task<IEnumerable<MeetingResponseDTO>> GetAllMeetingsAsync();
        Task<MeetingCreateDTO> CreateMeetingAsync(MeetingCreateDTO meetingCreateDTO);
        Task<MeetingUpdateDTO> UpdateMeetingAsync(int Id, MeetingUpdateDTO meetingUpdateDTO);
        Task<IEnumerable<AttendeeResponseDTO>> GetAttendeesAsync(int meetingId);
        Task<bool> DeleteMeetingAsync(int Id);
    }
}