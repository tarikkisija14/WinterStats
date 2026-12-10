using WinterStats.Model.Enums;

namespace WinterStats.Model.Requests;

public class StartListSearchObject : BaseSearchObject
{
    public int? RaceId { get; set; }
    public StartListStatus? Status { get; set; }
}

public class StartListInsertRequest
{
    public int RaceId { get; set; }
    public StartListStatus Status { get; set; } = StartListStatus.Provisional;
    public int Version { get; set; } = 1;
    public string? Notes { get; set; }
}

public class StartListUpdateRequest
{
    public StartListStatus Status { get; set; }
    public string? Notes { get; set; }
}
