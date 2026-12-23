namespace TaskManager.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public DateTime DueDate { get; set; }
    public bool IsCompleted { get; set; }
    public Priority Priority { get; set; } = Priority.Medium;
    public int? CategoryId { get; set; }
    public List<TaskHistoryEntry> History { get; set; } = new();
}

public enum Priority
{
    Low = 1,
    Medium = 2,
    High = 3
}
