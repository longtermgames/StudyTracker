using StudyTracker;

// Наша "база данных" пока что: обычный список в памяти.
// После закрытия программы данные пропадут. Это нормально для шага 1.
var sessions = new List<StudySession>();
int nextId = 1; // счётчик для Id: каждый новый Id на 1 больше предыдущего
// ===== ТЕСТОВЫЕ ДАННЫЕ =====
// Чтобы при каждом запуске не вводить всё руками.
// Когда проект будет готов, этот блок можно удалить.
sessions.Add(new StudySession
{
    Id = nextId++, Date = DateOnly.FromDateTime(DateTime.Today),
    Topic = "ООП", Minutes = 60, Level = Understanding.Understood, Notes = "4 принципа"
});
sessions.Add(new StudySession
{
    Id = nextId++, Date = DateOnly.FromDateTime(DateTime.Today),
    Topic = "CLR", Minutes = 90, Level = Understanding.Partially, Notes = "JIT vs AOT"
});
sessions.Add(new StudySession
{
    Id = nextId++, Date = DateOnly.FromDateTime(DateTime.Today),
    Topic = "SQL", Minutes = 45, Level = Understanding.NotUnderstood, Notes = ""
});




while (true)
{
    Console.WriteLine("===== StudyTracker =====");
    Console.WriteLine("1. Добавить занятие");
    Console.WriteLine("2. Показать все занятия");
    Console.WriteLine("3. Найти занятие по Id");
    Console.WriteLine("4. Удалить занятие");
    Console.WriteLine("5. Изменить занятие");       
    Console.WriteLine("6. Удалить все занятия");    
    Console.WriteLine("0. Выход");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1": Create(); break;
        case "2": GetAll(); break;
        case "3": GetById(); break;
        case "4": Delete(); break;
        case "5": Update(); break;       // новое
        case "6": DeleteAll(); break;    // новое
        case "0": return;
        default: Console.WriteLine("Нет такого пункта"); break;
    }
}

// ===== CREATE =====
void Create()
{
    Console.Write("Тема: ");
    string topic = Console.ReadLine() ?? "";   // ?? "": если ReadLine вернул null, берём пустую строку

    // Fail-fast: проверяем сразу и при ошибке выходим из метода
    if (string.IsNullOrWhiteSpace(topic))
    {
        Console.WriteLine("Ошибка: тема не может быть пустой");
        return;
    }

    int minutes = ReadInt("Сколько минут занимался: ");
    if (minutes < 1 || minutes > 1440)          // в сутках 1440 минут
    {
        Console.WriteLine("Ошибка: минут должно быть от 1 до 1440");
        return;
    }

    Console.WriteLine("Насколько понял тему? 1 - не понял, 2 - частично, 3 - понял");
    int levelNumber = ReadInt("Уровень: ");
    if (levelNumber < 1 || levelNumber > 3)
    {
        Console.WriteLine("Ошибка: уровень должен быть 1, 2 или 3");
        return;
    }

    Console.Write("Заметки (можно пусто): ");
    string notes = Console.ReadLine() ?? "";

    var session = new StudySession
    {
        Id = nextId++,                                   // взять текущий Id, потом увеличить счётчик
        Date = DateOnly.FromDateTime(DateTime.Today),    // сегодняшняя дата
        Topic = topic.Trim(),                            // Trim убирает пробелы по краям
        Minutes = minutes,
        Level = (Understanding)levelNumber,              // число → enum (1 → NotUnderstood)
        Notes = notes.Trim()
    };

    sessions.Add(session);
    Console.WriteLine($"Добавлено: {session}");
}

// ===== GET ALL =====
void GetAll()
{
    if (sessions.Count == 0)
    {
        Console.WriteLine("Пока нет ни одного занятия");
        return;
    }

    foreach (var session in sessions)
        Console.WriteLine(session);
}

// ===== GET BY ID =====
void GetById()
{
    int id = ReadInt("Введи Id: ");

    var session = sessions.FirstOrDefault(s => s.Id == id);
    // FirstOrDefault: "найди первый элемент, у которого Id == id,
    //                 а если такого нет, верни null"

    if (session is null)
    {
        Console.WriteLine($"Занятие с Id = {id} не найдено");
        return;
    }

    Console.WriteLine(session);
}

// ===== Del BY ID =====
void Delete()
{
    int id = ReadInt("Введи Id: ");

    var session = sessions.FirstOrDefault(s => s.Id == id);
    // FirstOrDefault: "найди первый элемент, у которого Id == id,
    //                 а если такого нет, верни null"

    if (session is null)
    {
        Console.WriteLine($"Занятие с Id = {id} не найдено");
        return;
    }
    sessions.Remove(session);
    Console.WriteLine($"Занятие {session.Topic} (Id = {id}) удалено");
}

// ===== DELETE ALL =====
void DeleteAll()
{
    if (sessions.Count == 0)
    {
        Console.WriteLine("Список и так пуст");
        return;
    }

    // Опасная операция → обязательно спрашиваем подтверждение
    Console.Write($"Точно удалить ВСЕ занятия ({sessions.Count} шт.)? (y/n): ");
    string? answer = Console.ReadLine();

    // ?. — если answer == null, дальше не идём (не будет ошибки)
    // ToLower() — чтобы "Y" и "y" считались одинаково
    if (answer?.Trim().ToLower() != "y")
    {
        Console.WriteLine("Отменено");
        return;
    }

    int count = sessions.Count;   // запоминаем ДО очистки: после Clear() будет 0
    sessions.Clear();
    Console.WriteLine($"Удалено занятий: {count}");
}

// ===== UPDATE =====
void Update()
{
    int id = ReadInt("Id занятия для изменения: ");

    var session = sessions.FirstOrDefault(s => s.Id == id);
    if (session is null)
    {
        Console.WriteLine($"Занятие с Id = {id} не найдено");
        return;
    }

    Console.WriteLine($"Сейчас: {session}");
    Console.WriteLine("Введи новые значения. Просто Enter = оставить как было.");

    // --- Тема ---
    Console.Write($"Тема [{session.Topic}]: ");
    string? topicInput = Console.ReadLine();
    // условие ? если_да : если_нет
    string newTopic = string.IsNullOrWhiteSpace(topicInput) ? session.Topic : topicInput.Trim();

    // --- Минуты ---
    int? minutesInput = ReadOptionalInt($"Минут [{session.Minutes}]: ");
    int newMinutes = minutesInput ?? session.Minutes;   // ?? — "если null, возьми старое"
    if (newMinutes < 1 || newMinutes > 1440)
    {
        Console.WriteLine("Ошибка: минут должно быть от 1 до 1440. Ничего не изменено");
        return;
    }

    // --- Уровень ---
    Console.WriteLine("Уровень: 1 - не понял, 2 - частично, 3 - понял");
    int? levelInput = ReadOptionalInt($"Уровень [{(int)session.Level}]: ");
    int newLevel = levelInput ?? (int)session.Level;
    if (newLevel < 1 || newLevel > 3)
    {
        Console.WriteLine("Ошибка: уровень должен быть 1, 2 или 3. Ничего не изменено");
        return;
    }

    // --- Заметки ---
    Console.Write($"Заметки [{session.Notes}]: ");
    string? notesInput = Console.ReadLine();
    string newNotes = string.IsNullOrWhiteSpace(notesInput) ? session.Notes : notesInput.Trim();

    // Все проверки пройдены → только теперь меняем объект
    session.Topic = newTopic;
    session.Minutes = newMinutes;
    session.Level = (Understanding)newLevel;
    session.Notes = newNotes;

    Console.WriteLine($"Обновлено: {session}");
}







// ===== ВСПОМОГАТЕЛЬНОЕ =====
// Спрашивает число, пока пользователь не введёт корректное.
// int.Parse("abc") уронил бы программу, а TryParse просто вернёт false.
int ReadInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int value))
            return value;

        Console.WriteLine("Нужно ввести целое число");
    }
}
// Как ReadInt, но пустой Enter разрешён: тогда возвращает null.
// int? — "число ИЛИ null"
int? ReadOptionalInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
            return null;                          // пользователь просто нажал Enter

        if (int.TryParse(input, out int value))
            return value;

        Console.WriteLine("Нужно ввести целое число или просто нажать Enter");
    }
}