using System;
using CommunityManager.Application.DTOs.Activity;

namespace CommunityManager.Application.DTOs.Meeting
{
    public class MeetingCreateDTO : ActivityCreateDTO
    {
        public string Location { get; set; } = string.Empty;
    }
}
