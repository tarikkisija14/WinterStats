namespace WinterStats.Services.Database.Entities;

public class AlpineSectorTime
{
    public int Id { get; set; }
    public int RaceResultRunId { get; set; }
    public int SectorNumber { get; set; }
    public int TimeMs { get; set; }
    public int? RankInSector { get; set; }
    public int? TimeBehindMs { get; set; }

    public RaceResultRun RaceResultRun { get; set; } = null!;
}
