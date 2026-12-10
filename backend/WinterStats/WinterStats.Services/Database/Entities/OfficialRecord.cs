namespace WinterStats.Services.Database.Entities;

public class OfficialRecord
{
    public int Id { get; set; }
    public int DisciplineId { get; set; }
    public int AthleteId { get; set; }
    public RecordType RecordType { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string? RecordValue { get; set; }
    public int? RaceId { get; set; }
    public DateOnly? AchievedOn { get; set; }
    public bool IsActive { get; set; } = true;

    public Discipline Discipline { get; set; } = null!;
    public Athlete Athlete { get; set; } = null!;
    public Race? Race { get; set; }
}
