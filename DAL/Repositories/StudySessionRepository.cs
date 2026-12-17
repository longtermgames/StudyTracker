using Abstractions.Interfaces;
using DAL.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Models.Entities;

namespace DAL.Repositories;

public class StudySessionRepository : IStudySessionRepository
{
    private readonly AppDbContext _context;

    public StudySessionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<StudySession>> GetAllAsync()
    {
        return await _context.StudySessions.ToListAsync();
    }

    public async Task<StudySession?> GetByIdAsync(int id)
    {
        return await _context.StudySessions.FindAsync(id);
    }

    public async Task<StudySession> AddAsync(StudySession session)
    {
        _context.StudySessions.Add(session);
        await _context.SaveChangesAsync();
        return session;
    }

    public async Task UpdateAsync(StudySession session)
    {
        _context.StudySessions.Update(session);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(StudySession session)
    {
        _context.StudySessions.Remove(session);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAllAsync()
    {
        await _context.StudySessions.ExecuteDeleteAsync();
    }
}