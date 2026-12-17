using Models.Entities;

namespace Abstractions.Interfaces;

public interface IStudySessionRepository
{
    Task<List<StudySession>> GetAllAsync();
    Task<StudySession?> GetByIdAsync(int id);
    Task<StudySession> AddAsync(StudySession session);
    Task UpdateAsync(StudySession session);
    Task DeleteAsync(StudySession session);
    Task DeleteAllAsync();
}