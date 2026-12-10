namespace WinterStats.Services.Database.Entities;

public class SkiJumpingRaceResult
{
    public int Id { get; set; }
    public int RaceResultId { get; set; }
    public decimal? TotalPoints { get; set; }

    public RaceResult RaceResult { get; set; } = null!;
    public ICollection<SkiJumpingJumpResult> JumpResults { get; set; } = new List<SkiJumpingJumpResult>();
}
