using WinterStats.Model.Enums;

namespace WinterStats.Model.Responses;

public class OfficialRecordResponse
{
    public int Id { get; set; }
    public int DisciplineId { get; set; }
    public int AthleteId { get; set; }
    public RecordType RecordType { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string? RecordValue { get; set; }
    public int? RaceId { get; set; }
    public DateOnly? AchievedOn { get; set; }
    public bool IsActive { get; set; }
}
