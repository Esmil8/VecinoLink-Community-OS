using System;
using CommunityManager.Application.DTOs.Activity;

namespace CommunityManager.Application.DTOs.WorkTask
{
    public class WorkTaskCreateDTO : ActivityCreateDTO
    {
        public int AssigneeId { get; set; }
        public int StatusId { get; set; }
        public string Location { get; set; } = string.Empty;
        public decimal CostBudget { get; set; }
    }
}
