using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager;

internal class Program
{
    private static readonly DataService DataService = new();
    private static AppData Data = new();

    private static void Main()
    {
        Data = DataService.Load();
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== TaskManager ===");
        while (true)
        {
            ShowMenu();
            string? choice = Console.ReadLine()?.Trim();
            Console.WriteLine();
            switch (choice)
            {
                case "1": AddTask(); break;
                case "2": ListTasks(Data.Tasks); break;
                case "3": EditTask(); break;
                case "4": ToggleCompleted(); break;
                case "5": DeleteTask(); break;
                case "6": SetPriority(); break;
                case "7": FilterPriority(); break;
                case "8": SortPriority(); break;
                case "9": ShowUrgent(); break;
                case "10": AddCategory(); break;
                case "11": AssignCategory(); break;
                case "12": RenameCategory(); break;
                case "13": ShowCategoryTasks(); break;
                case "14": DeleteCategory(); break;
                case "15": SearchTasks(); break;
                case "16": FilterDueDate(); break;
                case "17": ShowStatistics(); break;
                case "18": ShowOverdue(); break;
                case "19": CategorySummary(); break;
                case "20": ShowHistory(); break;
                case "21": DataService.Save(Data); Console.WriteLine("Данные сохранены."); break;
                case "22": DataService.ExportCsv(Data.Tasks, Data.Categories); break;
                case "0":
                    DataService.Save(Data);
                    Console.WriteLine("Данные сохранены. До свидания!");
                    return;
                default: Console.WriteLine("Неизвестный пункт меню."); break;
            }
            Console.WriteLine();
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine("--------------- МЕНЮ ---------------");
        Console.WriteLine("1. Добавить задачу");
        Console.WriteLine("2. Показать все задачи");
        Console.WriteLine("3. Изменить название или срок задачи");
        Console.WriteLine("4. Отметить задачу выполненной / открытой");
        Console.WriteLine("5. Удалить задачу");
        Console.WriteLine("6. Назначить / изменить приоритет");
        Console.WriteLine("7. Фильтр по приоритету");
        Console.WriteLine("8. Сортировка по приоритету");
        Console.WriteLine("9. Показать срочные задачи (срок в ближайшие 3 дня)");
        Console.WriteLine("10. Создать категорию");
        Console.WriteLine("11. Назначить категорию задаче");
        Console.WriteLine("12. Переименовать категорию");
        Console.WriteLine("13. Показать задачи категории");
        Console.WriteLine("14. Удалить категорию (задачи останутся без категории)");
        Console.WriteLine("15. Поиск по названию");
        Console.WriteLine("16. Фильтр по сроку");
        Console.WriteLine("17. Статистика выполненных и открытых задач");
        Console.WriteLine("18. Просроченные задачи");
        Console.WriteLine("19. Сводка по категориям");
        Console.WriteLine("20. История изменений статуса задачи");
        Console.WriteLine("21. Сохранить JSON");
        Console.WriteLine("22. Экспорт задач в CSV");
        Console.WriteLine("0. Выход");
        Console.Write("Выберите пункт: ");
    }

    private static string ReadRequired(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Console.ReadLine()?.Trim() ?? "";
            if (!string.IsNullOrWhiteSpace(value)) return value;
            Console.WriteLine("Значение не должно быть пустым.");
        }
    }

    private static int ReadInt(string prompt, int min = 1)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= min) return value;
            Console.WriteLine($"Введите целое число не меньше {min}.");
        }
    }

    private static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (DateTime.TryParse(Console.ReadLine(), out DateTime date)) return date.Date;
            Console.WriteLine("Неверная дата. Пример: 25.12.2026");
        }
    }

    private static TaskItem? FindTask()
    {
        int id = ReadInt("Введите ID задачи: ");
        var task = Data.Tasks.FirstOrDefault(t => t.Id == id);
        if (task == null) Console.WriteLine("Задача с таким ID не найдена.");
        return task;
    }

    private static Category? FindCategory()
    {
        int id = ReadInt("Введите ID категории: ");
        var category = Data.Categories.FirstOrDefault(c => c.Id == id);
        if (category == null) Console.WriteLine("Категория не найдена.");
        return category;
    }

    private static void AddTask()
    {
        string title = ReadRequired("Название: ");
        DateTime due = ReadDate("Срок (дд.мм.гггг): ");
        var task = new TaskItem { Id = Data.NextTaskId++, Title = title, DueDate = due };
        task.History.Add(new TaskHistoryEntry { Description = "Задача создана; статус: Открыта." });
        Data.Tasks.Add(task);
        DataService.Save(Data);
        Console.WriteLine($"Задача добавлена. ID: {task.Id}");
    }

    private static void ListTasks(IEnumerable<TaskItem> tasks)
    {
        var list = tasks.ToList();
        if (list.Count == 0) { Console.WriteLine("Задач нет."); return; }
        foreach (var task in list.OrderBy(t => t.Id)) PrintTask(task);
    }

    private static void PrintTask(TaskItem task)
    {
        string category = Data.Categories.FirstOrDefault(c => c.Id == task.CategoryId)?.Name ?? "Без категории";
        Console.WriteLine($"ID: {task.Id} | {task.Title} | Срок: {task.DueDate:dd.MM.yyyy} | " +
            $"Статус: {(task.IsCompleted ? "Выполнена" : "Открыта")} | Приоритет: {PriorityName(task.Priority)} | Категория: {category}");
    }

    private static string PriorityName(Priority p) => p switch
    {
        Priority.Low => "Низкий", Priority.Medium => "Средний", Priority.High => "Высокий", _ => "Средний"
    };

    private static Priority ReadPriority()
    {
        while (true)
        {
            Console.Write("Приоритет (1 — низкий, 2 — средний, 3 — высокий): ");
            if (int.TryParse(Console.ReadLine(), out int value) && value >= 1 && value <= 3)
                return (Priority)value;
            Console.WriteLine("Выберите 1, 2 или 3.");
        }
    }

    private static void EditTask()
    {
        var task = FindTask(); if (task == null) return;
        Console.WriteLine("1 — изменить название; 2 — изменить срок; 3 — оба поля");
        string choice = Console.ReadLine()?.Trim() ?? "";
        if (choice is "1" or "3") task.Title = ReadRequired("Новое название: ");
        if (choice is "2" or "3") task.DueDate = ReadDate("Новый срок (дд.мм.гггг): ");
        if (choice is not ("1" or "2" or "3")) { Console.WriteLine("Неверный выбор."); return; }
        DataService.Save(Data); Console.WriteLine("Задача изменена.");
    }

    private static void ToggleCompleted()
    {
        var task = FindTask(); if (task == null) return;
        task.IsCompleted = !task.IsCompleted;
        task.History.Add(new TaskHistoryEntry { Description = $"Статус изменён: {(task.IsCompleted ? "Выполнена" : "Открыта")}." });
        DataService.Save(Data); Console.WriteLine("Статус обновлён.");
    }

    private static void DeleteTask()
    {
        var task = FindTask(); if (task == null) return;
        Data.Tasks.Remove(task); DataService.Save(Data); Console.WriteLine("Задача удалена.");
    }

    private static void SetPriority()
    {
        var task = FindTask(); if (task == null) return;
        task.Priority = ReadPriority(); DataService.Save(Data); Console.WriteLine("Приоритет обновлён.");
    }

    private static void FilterPriority()
    {
        Priority p = ReadPriority();
        ListTasks(Data.Tasks.Where(t => t.Priority == p));
    }

    private static void SortPriority()
    {
        ListTasks(Data.Tasks.OrderByDescending(t => t.Priority).ThenBy(t => t.DueDate));
    }

    private static void ShowUrgent()
    {
        DateTime today = DateTime.Today;
        ListTasks(Data.Tasks.Where(t => !t.IsCompleted && t.DueDate >= today && t.DueDate <= today.AddDays(3))
            .OrderBy(t => t.DueDate));
    }

    private static void AddCategory()
    {
        string name = ReadRequired("Название категории: ");
        if (Data.Categories.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
        { Console.WriteLine("Такая категория уже существует."); return; }
        Data.Categories.Add(new Category { Id = Data.NextCategoryId++, Name = name });
        DataService.Save(Data); Console.WriteLine("Категория создана.");
    }

    private static void AssignCategory()
    {
        var task = FindTask(); if (task == null) return;
        if (Data.Categories.Count == 0) { Console.WriteLine("Сначала создайте категорию."); return; }
        Console.WriteLine("Категории:");
        foreach (var c in Data.Categories) Console.WriteLine($"{c.Id}. {c.Name}");
        int id = ReadInt("ID категории: ");
        if (!Data.Categories.Any(c => c.Id == id)) { Console.WriteLine("Категория не найдена."); return; }
        task.CategoryId = id; DataService.Save(Data); Console.WriteLine("Категория назначена.");
    }

    private static void RenameCategory()
    {
        var category = FindCategory(); if (category == null) return;
        string name = ReadRequired("Новое название: ");
        if (Data.Categories.Any(c => c.Id != category.Id && c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
        { Console.WriteLine("Категория с таким названием уже есть."); return; }
        category.Name = name; DataService.Save(Data); Console.WriteLine("Категория переименована.");
    }

    private static void ShowCategoryTasks()
    {
        var category = FindCategory(); if (category == null) return;
        ListTasks(Data.Tasks.Where(t => t.CategoryId == category.Id));
    }

    private static void DeleteCategory()
    {
        var category = FindCategory(); if (category == null) return;
        foreach (var task in Data.Tasks.Where(t => t.CategoryId == category.Id)) task.CategoryId = null;
        Data.Categories.Remove(category); DataService.Save(Data);
        Console.WriteLine("Категория удалена. Связанные задачи сохранены без категории.");
    }

    private static void SearchTasks()
    {
        string query = ReadRequired("Часть названия: ");
        ListTasks(Data.Tasks.Where(t => t.Title.Contains(query, StringComparison.OrdinalIgnoreCase)));
    }

    private static void FilterDueDate()
    {
        DateTime from = ReadDate("Дата от: ");
        DateTime to = ReadDate("Дата до: ");
        if (to < from) { Console.WriteLine("Конечная дата раньше начальной."); return; }
        ListTasks(Data.Tasks.Where(t => t.DueDate >= from && t.DueDate <= to).OrderBy(t => t.DueDate));
    }

    private static void ShowStatistics()
    {
        int completed = Data.Tasks.Count(t => t.IsCompleted);
        int open = Data.Tasks.Count - completed;
        Console.WriteLine($"Всего задач: {Data.Tasks.Count}; выполнено: {completed}; открыто: {open}.");
    }

    private static void ShowOverdue()
    {
        ListTasks(Data.Tasks.Where(t => !t.IsCompleted && t.DueDate < DateTime.Today).OrderBy(t => t.DueDate));
    }

    private static void CategorySummary()
    {
        foreach (var category in Data.Categories.OrderBy(c => c.Name))
        {
            int count = Data.Tasks.Count(t => t.CategoryId == category.Id);
            int done = Data.Tasks.Count(t => t.CategoryId == category.Id && t.IsCompleted);
            Console.WriteLine($"{category.Name}: всего {count}, выполнено {done}, открыто {count - done}");
        }
        int uncategorized = Data.Tasks.Count(t => t.CategoryId == null);
        Console.WriteLine($"Без категории: {uncategorized}");
    }

    private static void ShowHistory()
    {
        var task = FindTask(); if (task == null) return;
        if (task.History.Count == 0) { Console.WriteLine("История пуста."); return; }
        foreach (var entry in task.History.OrderBy(h => h.ChangedAt))
            Console.WriteLine($"{entry.ChangedAt:dd.MM.yyyy HH:mm:ss} — {entry.Description}");
    }
}
