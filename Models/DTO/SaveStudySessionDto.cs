using Models.Entities;

namespace Models.DTOs;

public class SaveStudySessionDto
{
    public string Topic { get; set; } = string.Empty;
    public int Minutes { get; set; }
    public Understanding Level { get; set; }
    public string Notes { get; set; } = string.Empty;
}