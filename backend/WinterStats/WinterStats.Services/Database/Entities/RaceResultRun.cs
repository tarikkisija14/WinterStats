namespace WinterStats.Services.Database.Entities;

public class RaceResultRun
{
    public int Id { get; set; }
    public int RaceResultId { get; set; }
    public RoundType RoundType { get; set; }
    public int RunNumber { get; set; }
    public int? TimeMs { get; set; }
    public int? TimeBehindMs { get; set; }
    public int? RankInRun { get; set; }
    public ResultStatus Status { get; set; } = ResultStatus.Finished;

    public RaceResult RaceResult { get; set; } = null!;
    public ICollection<AlpineSectorTime> SectorTimes { get; set; } = new List<AlpineSectorTime>();
    public ICollection<SkiathlonSegmentResult> SkiathlonSegments { get; set; } = new List<SkiathlonSegmentResult>();
    public ICollection<XcLapTime> LapTimes { get; set; } = new List<XcLapTime>();
    public ICollection<XcSplitTime> SplitTimes { get; set; } = new List<XcSplitTime>();
}
