namespace TaskManager.Models;

public class TaskHistoryEntry
{
    public DateTime ChangedAt { get; set; } = DateTime.Now;
    public string Description { get; set; } = "";
}
