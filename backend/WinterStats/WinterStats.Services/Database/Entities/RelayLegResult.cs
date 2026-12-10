namespace WinterStats.Services.Database.Entities;

public class RelayLegResult
{
    public int Id { get; set; }
    public int RelayRaceResultId { get; set; }
    public int AthleteId { get; set; }
    public int LegNumber { get; set; }
    public int? LegTimeMs { get; set; }
    public int? CumulativeTimeMs { get; set; }
    public int? RankAfterLeg { get; set; }
    public ResultStatus Status { get; set; } = ResultStatus.Finished;

    public RelayRaceResult RelayRaceResult { get; set; } = null!;
    public Athlete Athlete { get; set; } = null!;

    public BiathlonRelayLegResult? BiathlonLegResult { get; set; }
    public CrossCountryRelayLegResult? CrossCountryLegResult { get; set; }
    public NordicCombinedRelayLegResult? NordicCombinedLegResult { get; set; }
}
