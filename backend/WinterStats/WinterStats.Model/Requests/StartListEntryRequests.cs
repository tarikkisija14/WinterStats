using WinterStats.Model.Enums;

namespace WinterStats.Model.Requests;

public class StartListEntrySearchObject : BaseSearchObject
{
    public int? StartListId { get; set; }
    public int? AthleteId { get; set; }
    public EntryStatus? EntryStatus { get; set; }
}

public class StartListEntryInsertRequest
{
    public int StartListId { get; set; }
    public int AthleteId { get; set; }
    public int? StartNumber { get; set; }
    public EntryStatus EntryStatus { get; set; } = EntryStatus.Entered;
    public int? WorldCupPoints { get; set; }
    public string? Notes { get; set; }
}

public class StartListEntryUpdateRequest
{
    public int? StartNumber { get; set; }
    public EntryStatus EntryStatus { get; set; }
    public int? WorldCupPoints { get; set; }
    public string? Notes { get; set; }
}
