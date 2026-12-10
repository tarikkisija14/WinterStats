namespace WinterStats.Model.Responses;

public class AthletePointsRankingResponse
{
    public int Id { get; set; }
    public int AthleteId { get; set; }
    public int SeasonId { get; set; }
    public int DisciplineId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public int Rank { get; set; }
    public int Points { get; set; }
    public bool IsFinal { get; set; }
}
