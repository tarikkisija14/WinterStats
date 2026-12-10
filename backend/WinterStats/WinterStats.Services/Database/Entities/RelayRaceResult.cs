namespace WinterStats.Services.Database.Entities;

public class RelayRaceResult
{
    public int Id { get; set; }
    public int RaceId { get; set; }
    public int CountryId { get; set; }
    public int? TeamId { get; set; }
    public int? Rank { get; set; }
    public ResultStatus Status { get; set; } = ResultStatus.Finished;
    public int? TotalTimeMs { get; set; }
    public int? TimeBehindMs { get; set; }
    public decimal? Points { get; set; }
    public DataQuality DataQuality { get; set; } = DataQuality.Unknown;

    public Race Race { get; set; } = null!;
    public Country Country { get; set; } = null!;
    public Team? Team { get; set; }
    public ICollection<RelayLegResult> LegResults { get; set; } = new List<RelayLegResult>();
}
