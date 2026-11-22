using StudyTracker.DAL.Entities;

namespace StudyTracker.DAL.Repositories;

// Репозиторий: ТОЛЬКО хранение. Никаких проверок и никакого Console.
public class StudySessionRepository
{
    private readonly List<StudySession> _sessions = new();
    private int _nextId = 1;

    public StudySession Add(StudySession session)
    {
        session.Id = _nextId++;
        _sessions.Add(session);
        return session;
    }

    public List<StudySession> GetAll() => _sessions.ToList();

    public StudySession? GetById(int id) => _sessions.FirstOrDefault(s => s.Id == id);

    public bool Update(StudySession updated)
    {
        int index = _sessions.FindIndex(s => s.Id == updated.Id);
        if (index == -1)
            return false;

        _sessions[index] = updated;
        return true;
    }

    public bool Delete(int id)
    {
        var session = GetById(id);
        if (session is null)
            return false;

        _sessions.Remove(session);
        return true;
    }

    public int DeleteAll()
    {
        int count = _sessions.Count;
        _sessions.Clear();
        return count;
    }
}