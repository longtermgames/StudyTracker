using StudyTracker.DAL.Entities;
using StudyTracker.DAL.Repositories;

namespace StudyTracker.BLL.Services;

// Сервис: все ПРАВИЛА живут здесь.
// Он не знает, откуда пришли данные (консоль, сайт, API), ему это неважно.
public class StudySessionService
{
    private readonly StudySessionRepository _repository;

    // Репозиторий передаётся снаружи через конструктор (Dependency Injection)
    public StudySessionService(StudySessionRepository repository)
    {
        _repository = repository;
    }

    public StudySession Create(string topic, int minutes, int level, string notes)
    {
        Validate(topic, minutes, level);   // fail-fast: сначала проверка, потом сохранение

        var session = new StudySession
        {
            Date = DateOnly.FromDateTime(DateTime.Today),
            Topic = topic.Trim(),
            Minutes = minutes,
            Level = (Understanding)level,
            Notes = notes.Trim()
        };

        return _repository.Add(session);
    }

    public List<StudySession> GetAll() => _repository.GetAll();

    public StudySession GetById(int id)
    {
        // Сервис не возвращает null: если не нашли, сразу сообщаем об ошибке
        return _repository.GetById(id)
            ?? throw new KeyNotFoundException($"Занятие с Id = {id} не найдено");
    }

    public StudySession Update(int id, string topic, int minutes, int level, string notes)
    {
        var existing = GetById(id);        // если такого нет, здесь вылетит исключение
        Validate(topic, minutes, level);   // ВСЕ проверки до изменения данных

        var updated = new StudySession
        {
            Id = id,
            Date = existing.Date,          // дату занятия не меняем
            Topic = topic.Trim(),
            Minutes = minutes,
            Level = (Understanding)level,
            Notes = notes.Trim()
        };

        _repository.Update(updated);
        return updated;
    }

    public StudySession Delete(int id)
    {
        var session = GetById(id);
        _repository.Delete(id);
        return session;                    // возвращаем удалённое, чтобы меню показало, что именно удалено
    }

    public int DeleteAll() => _repository.DeleteAll();

    // Вместо Console.WriteLine сервис бросает исключение.
    // Как показать ошибку пользователю, решает слой PL.
    private static void Validate(string topic, int minutes, int level)
    {
        if (string.IsNullOrWhiteSpace(topic))
            throw new ArgumentException("Тема не может быть пустой");

        if (minutes < 1 || minutes > 1440)
            throw new ArgumentException("Минут должно быть от 1 до 1440");

        if (level < 1 || level > 3)
            throw new ArgumentException("Уровень должен быть 1, 2 или 3");
    }
}