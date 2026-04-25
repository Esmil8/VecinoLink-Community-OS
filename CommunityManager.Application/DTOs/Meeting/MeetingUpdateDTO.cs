using CommunityManager.Application.DTOs.Activity;

namespace CommunityManager.Application.DTOs.Meeting
{
    public class MeetingUpdateDTO : ActivityUpdateDTO
    {
        public string Location { get; set; } = string.Empty;
    }
}
