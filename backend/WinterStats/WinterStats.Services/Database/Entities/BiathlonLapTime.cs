namespace WinterStats.Services.Database.Entities;

public class BiathlonLapTime
{
    public int Id { get; set; }
    public int BiathlonRaceResultId { get; set; }
    public int LapNumber { get; set; }
    public int LapTimeMs { get; set; }
    public int CumulativeTimeMs { get; set; }
    public int? RankAfterLap { get; set; }

    public BiathlonRaceResult BiathlonRaceResult { get; set; } = null!;
}
