
namespace CommunityManager.Domain.Entities
{
    public class Status
    {
        public int StatusId { get; set; }
        public string Name { get; set; } = string.Empty;
        public virtual ICollection<WorkTask> Tasks { get; set; } = [];
    }
}