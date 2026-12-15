using Microsoft.EntityFrameworkCore;
using Models.Entities;

namespace DAL.EntityFramework;

public class AppDbContext : DbContext
{
    // Настройки (какая БД, где файл) приходят снаружи, из Program.cs
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Таблица StudySessions
    public DbSet<StudySession> StudySessions { get; set; }
}