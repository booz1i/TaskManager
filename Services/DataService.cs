using System.Text.Json;
using TaskManager.Models;

namespace TaskManager.Services;

public class DataService
{
    private readonly string _jsonPath = Path.Combine(AppContext.BaseDirectory, "tasks.json");
    private readonly JsonSerializerOptions _options = new() { WriteIndented = true };

    public AppData Load()
    {
        try
        {
            if (!File.Exists(_jsonPath)) return new AppData();
            return JsonSerializer.Deserialize<AppData>(File.ReadAllText(_jsonPath), _options) ?? new AppData();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Не удалось загрузить JSON: {ex.Message}");
            return new AppData();
        }
    }

    public void Save(AppData data)
    {
        try
        {
            File.WriteAllText(_jsonPath, JsonSerializer.Serialize(data, _options));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка сохранения: {ex.Message}");
        }
    }

    public void ExportCsv(IEnumerable<TaskItem> tasks, IEnumerable<Category> categories)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "tasks.csv");
        var categoryMap = categories.ToDictionary(c => c.Id, c => c.Name);
        static string Escape(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";
        using var writer = new StreamWriter(path, false, System.Text.Encoding.UTF8);
        writer.WriteLine("ID;Название;Срок;Статус;Приоритет;Категория");
        foreach (var task in tasks)
        {
            string category = task.CategoryId.HasValue && categoryMap.TryGetValue(task.CategoryId.Value, out var name)
                ? name : "";
            writer.WriteLine($"{task.Id};{Escape(task.Title)};{task.DueDate:yyyy-MM-dd};{(task.IsCompleted ? "Выполнена" : "Открыта")};{task.Priority};{Escape(category)}");
        }
        Console.WriteLine($"CSV экспортирован: {path}");
    }
}
