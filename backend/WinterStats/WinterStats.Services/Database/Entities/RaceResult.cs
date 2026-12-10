namespace WinterStats.Services.Database.Entities;

public class RaceResult
{
    public int Id { get; set; }
    public int RaceId { get; set; }
    public int AthleteId { get; set; }
    public int? StartNumber { get; set; }
    public int? Rank { get; set; }
    public ResultStatus Status { get; set; } = ResultStatus.Finished;
    public int? TotalTimeMs { get; set; }
    public int? TimeBehindMs { get; set; }
    public decimal? Points { get; set; }
    public DataQuality DataQuality { get; set; } = DataQuality.Unknown;

    public Race Race { get; set; } = null!;
    public Athlete Athlete { get; set; } = null!;
    public ICollection<RaceResultRun> Runs { get; set; } = new List<RaceResultRun>();
    public ICollection<RaceRoundResult> RoundResults { get; set; } = new List<RaceRoundResult>();
    public ICollection<RaceResultCorrection> Corrections { get; set; } = new List<RaceResultCorrection>();

    public SkiJumpingRaceResult? SkiJumpingResult { get; set; }
    public SkiFlyingRaceResult? SkiFlyingResult { get; set; }
    public BiathlonRaceResult? BiathlonResult { get; set; }
    public NordicCombinedRaceResult? NordicCombinedResult { get; set; }
}
