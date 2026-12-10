using WinterStats.Model.Enums;

namespace WinterStats.Model.Responses;

public class WsSeasonResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public SeasonType SeasonType { get; set; }
    public int StartYear { get; set; }
    public int EndYear { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}
