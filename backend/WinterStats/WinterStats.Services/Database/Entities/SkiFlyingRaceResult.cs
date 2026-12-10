namespace WinterStats.Services.Database.Entities;

public class SkiFlyingRaceResult
{
    public int Id { get; set; }
    public int RaceResultId { get; set; }
    public decimal? TotalPoints { get; set; }
    public decimal? BestDistanceM { get; set; }

    public RaceResult RaceResult { get; set; } = null!;
}
