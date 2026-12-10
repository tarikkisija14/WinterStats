namespace WinterStats.Services.Database.Entities;

public class NordicCombinedRaceResult
{
    public int Id { get; set; }
    public int RaceResultId { get; set; }
    public decimal? TotalJumpPoints { get; set; }
    public int? XcTimeMs { get; set; }
    public int? GundersonTimeDifferenceMs { get; set; }
    public int? XcRank { get; set; }
    public int? JumpRank { get; set; }

    public RaceResult RaceResult { get; set; } = null!;
    public ICollection<NordicCombinedRelayLegResult> RelayLegResults { get; set; } = new List<NordicCombinedRelayLegResult>();
}
