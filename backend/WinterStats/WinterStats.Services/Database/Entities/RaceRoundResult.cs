namespace WinterStats.Services.Database.Entities;

public class RaceRoundResult
{
    public int Id { get; set; }
    public int RaceRoundId { get; set; }
    public int RaceResultId { get; set; }
    public int? TimeMs { get; set; }
    public int? RankInRound { get; set; }
    public ResultStatus Status { get; set; } = ResultStatus.Finished;

    public RaceRound RaceRound { get; set; } = null!;
    public RaceResult RaceResult { get; set; } = null!;
}
