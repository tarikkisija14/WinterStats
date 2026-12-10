namespace WinterStats.Services.Database.Entities;

public class NordicCombinedRelayLegResult
{
    public int Id { get; set; }
    public int RelayLegResultId { get; set; }
    public int NordicCombinedRaceResultId { get; set; }
    public decimal? JumpPoints { get; set; }
    public int? XcTimeMs { get; set; }

    public RelayLegResult RelayLegResult { get; set; } = null!;
    public NordicCombinedRaceResult NordicCombinedRaceResult { get; set; } = null!;
}
