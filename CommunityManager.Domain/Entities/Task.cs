using CommunityManager.Domain.Entities;


namespace CommunityManager.Domain.Entities
{
    public class WorkTask : Activity
{
    public int AssigneeId { get; set; }
    public virtual Member Assignee { get; set; } = null!; 
    
    public int StatusId { get; set; }
    public virtual Status Status { get; set; } = null!;

    public string Location { get; set; } = string.Empty;
    public decimal CostBudget { get; set; }
    public string CreatorIdentityId { get; set; } = string.Empty;
}
}