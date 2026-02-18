namespace SimpleTaskManager.Models.Task
{
    public class CreateTaskRequestModel
    {
            public required string Name { get; set; }
            public required string Description { get; set; }
            public required SimpleTaskManager.Models.DBModels.TaskStatus Status { get; set; }
        }
}
