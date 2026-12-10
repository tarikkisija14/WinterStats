using WinterStats.Model.Enums;

namespace WinterStats.Model.Requests;

public class OfficialRecordSearchObject : BaseSearchObject
{
    public int? DisciplineId { get; set; }
    public int? AthleteId { get; set; }
    public RecordType? RecordType { get; set; }
    public bool? IsActive { get; set; }
}

public class OfficialRecordInsertRequest
{
    public int DisciplineId { get; set; }
    public int AthleteId { get; set; }
    public RecordType RecordType { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string? RecordValue { get; set; }
    public int? RaceId { get; set; }
    public DateOnly? AchievedOn { get; set; }
    public bool IsActive { get; set; } = true;
}

public class OfficialRecordUpdateRequest
{
    public string? RecordValue { get; set; }
    public int? RaceId { get; set; }
    public DateOnly? AchievedOn { get; set; }
    public bool IsActive { get; set; }
}
