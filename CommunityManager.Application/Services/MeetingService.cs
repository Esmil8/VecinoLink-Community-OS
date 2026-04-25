using CommunityManager.Application.DTOs.Meeting;
using CommunityManager.Application.Interfaces;
using CommunityManager.Domain.Entities;
using CommunityManager.Domain.Interfaces;

namespace CommunityManager.Application.Services
{
    public class MeetingService(IMeetingRepository meetingRepository, IAttendanceRepository attendanceRepository) : IMeetingService
    {
        public async Task<MeetingResponseDTO> GetMeetingByIdAsync(int Id)
        {
            var meeting = await meetingRepository.GetByIdAsync(Id);
            if (meeting == null) return null!;

            return new MeetingResponseDTO
            {
                ActivityId = meeting.ActivityId,
                Title = meeting.Title,
                Description = meeting.Description,
                ScheduledDate = meeting.ScheduledDate,
                ActivityTypeId = meeting.ActivityTypeId,
                Location = meeting.Location
            };
        }

        public async Task<IEnumerable<MeetingResponseDTO>> GetAllMeetingsAsync()
        {
            var meetings = await meetingRepository.GetAllAsync();
            return meetings.Select(m => new MeetingResponseDTO
            {
                ActivityId = m.ActivityId,
                Title = m.Title,
                Description = m.Description,
                ScheduledDate = m.ScheduledDate,
                ActivityTypeId = m.ActivityTypeId,
                Location = m.Location
            });
        }

        public async Task<MeetingCreateDTO> CreateMeetingAsync(MeetingCreateDTO meetingCreateDTO)
        {
            var meeting = new Meeting
            {
                Title = meetingCreateDTO.Title,
                Description = meetingCreateDTO.Description,
                ScheduledDate = meetingCreateDTO.ScheduledDate,
                ActivityTypeId = meetingCreateDTO.ActivityTypeId,
                Location = meetingCreateDTO.Location
            };

            await meetingRepository.AddAsync(meeting);
            return meetingCreateDTO;
        }

        public async Task<MeetingUpdateDTO> UpdateMeetingAsync(int Id, MeetingUpdateDTO meetingUpdateDTO)
        {
            var meeting = await meetingRepository.GetByIdAsync(Id);
            if (meeting == null) throw new KeyNotFoundException($"Meeting with ID {Id} not found.");

            meeting.Title = meetingUpdateDTO.Title;
            meeting.Description = meetingUpdateDTO.Description;
            meeting.ScheduledDate = meetingUpdateDTO.ScheduledDate;
            meeting.ActivityTypeId = meetingUpdateDTO.ActivityTypeId;
            meeting.Location = meetingUpdateDTO.Location;

            await meetingRepository.UpdateAsync(meeting);
            return meetingUpdateDTO;
        }

        public async Task<bool> DeleteMeetingAsync(int Id)
        {
            var meeting = await meetingRepository.GetByIdAsync(Id);
            if (meeting == null) return false;

            await meetingRepository.DeleteAsync(meeting);
            return true;
        }

        public async Task<IEnumerable<AttendeeResponseDTO>> GetAttendeesAsync(int meetingId)
        {
            var attendances = await attendanceRepository.GetAttendancesByMeetingAsync(meetingId);
            return attendances.Select(a => new AttendeeResponseDTO
            {
                MemberName = $"{a.Member.Name} {a.Member.LastName}",
                CheckInTime = DateTime.Now
            });
        }
    }
}
