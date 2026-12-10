namespace WinterStats.Services.Database.Entities;

public class SkiathlonSegmentResult
{
    public int Id { get; set; }
    public int RaceResultRunId { get; set; }
    public int SegmentNumber { get; set; }
    public XcTechnique Technique { get; set; }
    public int DistanceM { get; set; }
    public int? TimeMs { get; set; }
    public int? RankInSegment { get; set; }

    public RaceResultRun RaceResultRun { get; set; } = null!;
}
