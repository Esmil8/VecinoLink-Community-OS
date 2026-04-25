using System;
using CommunityManager.Application.DTOs.Activity;

namespace CommunityManager.Application.DTOs.Meeting
{
    public class MeetingResponseDTO : ActivityResponseDTO
    {
        public string Location { get; set; } = string.Empty;
    }
}
