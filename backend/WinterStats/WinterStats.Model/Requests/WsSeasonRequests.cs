using WinterStats.Model.Enums;
using WinterStats.Model.SearchObjects;

namespace WinterStats.Model.Requests;

public class WsSeasonSearchObject : BaseSearchObject
{
    public SeasonType? SeasonType { get; set; }
    public int? StartYear { get; set; }
    public int? EndYear { get; set; }
}

public class WsSeasonInsertRequest
{
    public string Name { get; set; } = string.Empty;
    public SeasonType SeasonType { get; set; } = SeasonType.Winter;
    public int StartYear { get; set; }
    public int EndYear { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}

public class WsSeasonUpdateRequest
{
    public string Name { get; set; } = string.Empty;
    public SeasonType SeasonType { get; set; } = SeasonType.Winter;
    public int StartYear { get; set; }
    public int EndYear { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}
