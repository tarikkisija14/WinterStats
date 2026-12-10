namespace WinterStats.Services.Database.Entities;

public class AlpineCombinedResult
{
    public int Id { get; set; }
    public int RaceResultId { get; set; }
    public int? DownhillRaceResultId { get; set; }
    public int? SlalomRaceResultId { get; set; }
    public int? TotalTimeMs { get; set; }

    public RaceResult RaceResult { get; set; } = null!;
    public RaceResult? DownhillRaceResult { get; set; }
    public RaceResult? SlalomRaceResult { get; set; }
}
