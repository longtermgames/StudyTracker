using StudyTracker.BLL.Services;

namespace StudyTracker.PL;

// Меню: ТОЛЬКО ввод и вывод. Проверки правил делегирует сервису.
public class ConsoleMenu
{
    private readonly StudySessionService _service;

    public ConsoleMenu(StudySessionService service)
    {
        _service = service;
    }

    public void Run()
    {
        while (true)
        {
            PrintMenu();
            string? choice = Console.ReadLine();

            if (choice == "0")
                return;

            // Все ожидаемые ошибки из сервиса ловим в одном месте
            try
            {
                switch (choice)
                {
                    case "1": Create(); break;
                    case "2": GetAll(); break;
                    case "3": GetById(); break;
                    case "4": Delete(); break;
                    case "5": Update(); break;
                    case "6": DeleteAll(); break;
                    default: Console.WriteLine("Нет такого пункта"); break;
                }
            }
            catch (ArgumentException ex)    { Console.WriteLine($"Ошибка: {ex.Message}"); }
            catch (KeyNotFoundException ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("===== StudyTracker =====");
        Console.WriteLine("1. Добавить занятие");
        Console.WriteLine("2. Показать все занятия");
        Console.WriteLine("3. Найти занятие по Id");
        Console.WriteLine("4. Удалить занятие");
        Console.WriteLine("5. Изменить занятие");
        Console.WriteLine("6. Удалить все занятия");
        Console.WriteLine("0. Выход");
        Console.Write("Выбор: ");
    }

    private void Create()
    {
        string topic = ReadString("Тема: ");
        int minutes = ReadInt("Сколько минут занимался: ");
        Console.WriteLine("Насколько понял тему? 1 - не понял, 2 - частично, 3 - понял");
        int level = ReadInt("Уровень: ");
        string notes = ReadString("Заметки (можно пусто): ");

        var session = _service.Create(topic, minutes, level, notes);
        Console.WriteLine($"Добавлено: {session}");
    }

    private void GetAll() => PrintAll();

    private void GetById()
    {
        int id = ReadInt("Введи Id: ");
        Console.WriteLine(_service.GetById(id));
    }

    private void Delete()
    {
        if (!PrintAll()) return;   // показываем список, чтобы было видно Id

        int id = ReadInt("Id занятия для удаления: ");
        var deleted = _service.Delete(id);
        Console.WriteLine($"Занятие {deleted.Topic} (Id = {id}) удалено");
    }

    private void Update()
    {
        if (!PrintAll()) return;

        int id = ReadInt("Id занятия для изменения: ");
        var current = _service.GetById(id);

        Console.WriteLine("Введи новые значения. Просто Enter = оставить как было.");
        string topic = ReadOptionalString($"Тема [{current.Topic}]: ") ?? current.Topic;
        int minutes = ReadOptionalInt($"Минут [{current.Minutes}]: ") ?? current.Minutes;
        Console.WriteLine("Уровень: 1 - не понял, 2 - частично, 3 - понял");
        int level = ReadOptionalInt($"Уровень [{(int)current.Level}]: ") ?? (int)current.Level;
        string notes = ReadOptionalString($"Заметки [{current.Notes}]: ") ?? current.Notes;

        var updated = _service.Update(id, topic, minutes, level, notes);
        Console.WriteLine($"Обновлено: {updated}");
    }

    private void DeleteAll()
    {
        if (_service.GetAll().Count == 0)
        {
            Console.WriteLine("Список и так пуст");
            return;
        }

        Console.Write("Точно удалить ВСЕ занятия? (y/n): ");
        if (Console.ReadLine()?.Trim().ToLower() != "y")
        {
            Console.WriteLine("Отменено");
            return;
        }

        int count = _service.DeleteAll();
        Console.WriteLine($"Удалено занятий: {count}");
    }

    // ===== ВСПОМОГАТЕЛЬНОЕ =====

    // Печатает все занятия. Возвращает false, если список пуст
    private bool PrintAll()
    {
        var sessions = _service.GetAll();
        if (sessions.Count == 0)
        {
            Console.WriteLine("Пока нет ни одного занятия");
            return false;
        }

        foreach (var session in sessions)
            Console.WriteLine(session);

        return true;
    }

    private static string ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    // Пустой ввод → null (значит, "оставить как было")
    private static string? ReadOptionalString(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        return string.IsNullOrWhiteSpace(input) ? null : input;
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value))
                return value;

            Console.WriteLine("Нужно ввести целое число");
        }
    }

    private static int? ReadOptionalInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                return null;

            if (int.TryParse(input, out int value))
                return value;

            Console.WriteLine("Нужно ввести целое число или просто нажать Enter");
        }
    }
}