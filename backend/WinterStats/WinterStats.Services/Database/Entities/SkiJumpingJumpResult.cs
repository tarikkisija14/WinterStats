namespace WinterStats.Services.Database.Entities;

public class SkiJumpingJumpResult
{
    public int Id { get; set; }
    public int SkiJumpingRaceResultId { get; set; }
    public int JumpNumber { get; set; }
    public decimal? DistanceM { get; set; }
    public int StartGate { get; set; }
    public decimal? WindMs { get; set; }
    public decimal? JudgeAScore { get; set; }
    public decimal? JudgeBScore { get; set; }
    public decimal? JudgeCScore { get; set; }
    public decimal? JudgeDScore { get; set; }
    public decimal? JudgeEScore { get; set; }
    public decimal? StylePoints { get; set; }
    public decimal? DistancePoints { get; set; }
    public decimal? GateCompensation { get; set; }
    public decimal? WindCompensation { get; set; }
    public decimal? TotalJumpPoints { get; set; }
    public int? RankAfterJump { get; set; }

    public SkiJumpingRaceResult SkiJumpingRaceResult { get; set; } = null!;
}
