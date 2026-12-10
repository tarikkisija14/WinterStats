namespace WinterStats.Services.Database.Entities;

public class XcLapTime
{
    public int Id { get; set; }
    public int RaceResultRunId { get; set; }
    public int LapNumber { get; set; }
    public int LapTimeMs { get; set; }
    public int CumulativeTimeMs { get; set; }
    public int? RankAfterLap { get; set; }

    public RaceResultRun RaceResultRun { get; set; } = null!;
}
