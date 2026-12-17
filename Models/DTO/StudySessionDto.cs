using Models.Entities;

namespace Models.DTOs;

public class StudySessionDto
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public string Topic { get; set; } = string.Empty;
    public int Minutes { get; set; }
    public Understanding Level { get; set; }
    public string Notes { get; set; } = string.Empty;
}