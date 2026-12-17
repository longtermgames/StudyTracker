using Abstractions.Interfaces;
using Mapster;
using Models.DTOs;
using Models.Entities;

namespace BLL.Services;

// Сервис: все правила живут здесь
public class StudySessionService : IStudySessionService
{
    private readonly IStudySessionRepository _repository;

    public StudySessionService(IStudySessionRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<StudySessionDto>> GetAllAsync()
    {
        var sessions = await _repository.GetAllAsync();
        return sessions.Adapt<List<StudySessionDto>>();
    }

    public async Task<StudySessionDto> GetByIdAsync(int sessionId)
    {
        var session = await FindOrThrowAsync(sessionId);
        return session.Adapt<StudySessionDto>();
    }

    public async Task<StudySessionDto> CreateAsync(SaveStudySessionDto dto)
    {
        Validate(dto);

        var session = dto.Adapt<StudySession>();              // DTO → новая сущность
        session.Date = DateOnly.FromDateTime(DateTime.Today); // дату ставим сами

        await _repository.AddAsync(session);
        return session.Adapt<StudySessionDto>();
    }

    public async Task<StudySessionDto> UpdateAsync(int sessionId, SaveStudySessionDto dto)
    {
        Validate(dto);

        var session = await FindOrThrowAsync(sessionId);
        dto.Adapt(session);   // копируем поля в найденную сущность, Id и Date не меняются

        await _repository.UpdateAsync(session);
        return session.Adapt<StudySessionDto>();
    }

    public async Task DeleteAsync(int sessionId)
    {
        var session = await FindOrThrowAsync(sessionId);
        await _repository.DeleteAsync(session);
    }

    public async Task DeleteAllAsync()
    {
        await _repository.DeleteAllAsync();
    }

    // Нашли: возвращаем. Не нашли: ошибка с сообщением
    private async Task<StudySession> FindOrThrowAsync(int sessionId)
    {
        return await _repository.GetByIdAsync(sessionId)
            ?? throw new KeyNotFoundException($"Занятие с Id = {sessionId} не найдено");
    }

    private static void Validate(SaveStudySessionDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Topic))
            throw new ArgumentException("Тема не может быть пустой");

        if (dto.Minutes < 1 || dto.Minutes > 1440)
            throw new ArgumentException("Минут должно быть от 1 до 1440");

        if (!Enum.IsDefined(dto.Level))
            throw new ArgumentException("Уровень должен быть 1, 2 или 3");
    }
}