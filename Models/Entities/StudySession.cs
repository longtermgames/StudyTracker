namespace Models.Entities;

public enum Understanding
{
    NotUnderstood = 1,
    Partially = 2,
    Understood = 3
}

public class StudySession
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public string Topic { get; set; } = string.Empty;
    public int Minutes { get; set; }
    public Understanding Level { get; set; }
    public string Notes { get; set; } = string.Empty;
}