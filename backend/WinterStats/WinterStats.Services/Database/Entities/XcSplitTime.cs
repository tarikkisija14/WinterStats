namespace WinterStats.Services.Database.Entities;

public class XcSplitTime
{
    public int Id { get; set; }
    public int RaceResultRunId { get; set; }
    public int SplitPointId { get; set; }
    public int TimeMs { get; set; }
    public int? RankAtSplit { get; set; }
    public int? TimeBehindMs { get; set; }

    public RaceResultRun RaceResultRun { get; set; } = null!;
    public SplitPoint SplitPoint { get; set; } = null!;
}
