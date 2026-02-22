namespace SimpleTaskManager.Entities
{
    public class TaskItem: BaseEntity
    {
        public required string Name { get; set; }
        public required string Description { get; set; }
        public required Enums.TaskStatus Status { get; set; }
    }
}
