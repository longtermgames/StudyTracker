using Abstractions.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]   // [controller] = имя класса без "Controller" → api/StudySession
public class StudySessionController : ControllerBase
{
    private readonly IStudySessionService _service;

    public StudySessionController(IStudySessionService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<StudySessionDto>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{sessionId}")]   // {sessionId} берётся из адреса: api/StudySession/5
    public async Task<ActionResult<StudySessionDto>> GetById(int sessionId)
    {
        return Ok(await _service.GetByIdAsync(sessionId));
    }

    [HttpPost]
    public async Task<ActionResult<StudySessionDto>> Create(SaveStudySessionDto dto)   // dto берётся из JSON
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { sessionId = created.Id }, created);
    }

    [HttpPut("{sessionId}")]
    public async Task<ActionResult<StudySessionDto>> Update(int sessionId, SaveStudySessionDto dto)
    {
        return Ok(await _service.UpdateAsync(sessionId, dto));
    }

    [HttpDelete("{sessionId}")]
    public async Task<IActionResult> Delete(int sessionId)
    {
        await _service.DeleteAsync(sessionId);
        return NoContent();
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteAll()
    {
        await _service.DeleteAllAsync();
        return NoContent();
    }
}