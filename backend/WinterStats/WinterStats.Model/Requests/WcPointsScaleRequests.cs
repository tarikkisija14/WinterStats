
namespace WinterStats.Model.Requests;

public class WcPointsScaleSearchObject : BaseSearchObject
{
    public int? SeasonId { get; set; }
    public int? DisciplineId { get; set; }
    public string? EventType { get; set; }
}

public class WcPointsScaleInsertRequest
{
    public int SeasonId { get; set; }
    public int DisciplineId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public int Rank { get; set; }
    public int Points { get; set; }
}

public class WcPointsScaleUpdateRequest
{
    public int Points { get; set; }
}
