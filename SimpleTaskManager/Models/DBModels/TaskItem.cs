using SimpleTaskManager.Models.DBModels.BaseModels;

namespace SimpleTaskManager.Models.DBModels
{
    public enum TaskStatus
    {
        New,
        InProgress,
        Done
    }
    public class TaskItem: BaseModel
    {
        public required string Name { get; set; }
        public required string Description { get; set; }
        public required TaskStatus Status { get; set; }
    }
}
