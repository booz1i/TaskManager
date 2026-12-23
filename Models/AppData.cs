namespace TaskManager.Models;

public class AppData
{
    public List<TaskItem> Tasks { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public int NextTaskId { get; set; } = 1;
    public int NextCategoryId { get; set; } = 1;
}
