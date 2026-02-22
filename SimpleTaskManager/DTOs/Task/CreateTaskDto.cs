namespace SimpleTaskManager.DTOs.Task
{
    public class CreateTaskDto
    {
            public required string Name { get; set; }
            public required string Description { get; set; }
            public required SimpleTaskManager.Enums.TaskStatus Status { get; set; }
        }
}
