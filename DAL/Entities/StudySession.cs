namespace StudyTracker.DAL.Entities;

// enum — набор фиксированных вариантов. Номера задаём явно,
// чтобы пользователь в меню вводил 1, 2 или 3
public enum Understanding
{
    NotUnderstood = 1,  // не понял
    Partially = 2,      // понял частично
    Understood = 3      // понял, могу объяснить
}

// Класс — "чертёж" одного занятия
public class StudySession
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }                  // только дата, без времени
    public string Topic { get; set; } = string.Empty;   // = string.Empty, чтобы не было null
    public int Minutes { get; set; }
    public Understanding Level { get; set; }
    public string Notes { get; set; } = string.Empty;

    // Как печатать занятие через Console.WriteLine(session)
    public override string ToString() =>
        $"[{Id}] {Date:dd.MM.yyyy} | {Topic} | {Minutes} мин | {Level} | {Notes}";
}