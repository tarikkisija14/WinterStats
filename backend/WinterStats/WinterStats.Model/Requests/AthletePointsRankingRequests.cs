
namespace WinterStats.Model.Requests;

public class AthletePointsRankingSearchObject : BaseSearchObject
{
    public int? AthleteId { get; set; }
    public int? SeasonId { get; set; }
    public int? DisciplineId { get; set; }
    public bool? IsFinal { get; set; }
}

public class AthletePointsRankingInsertRequest
{
    public int AthleteId { get; set; }
    public int SeasonId { get; set; }
    public int DisciplineId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public int Rank { get; set; }
    public int Points { get; set; }
    public bool IsFinal { get; set; }
}

public class AthletePointsRankingUpdateRequest
{
    public int Rank { get; set; }
    public int Points { get; set; }
    public bool IsFinal { get; set; }
}
