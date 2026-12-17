using Models.DTOs;

namespace Abstractions.Interfaces;

public interface IStudySessionService
{
    Task<List<StudySessionDto>> GetAllAsync();
    Task<StudySessionDto> GetByIdAsync(int sessionId);
    Task<StudySessionDto> CreateAsync(SaveStudySessionDto dto);
    Task<StudySessionDto> UpdateAsync(int sessionId, SaveStudySessionDto dto);
    Task DeleteAsync(int sessionId);
    Task DeleteAllAsync();
}