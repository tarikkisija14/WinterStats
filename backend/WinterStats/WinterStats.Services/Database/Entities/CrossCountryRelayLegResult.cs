namespace WinterStats.Services.Database.Entities;

public class CrossCountryRelayLegResult
{
    public int Id { get; set; }
    public int RelayLegResultId { get; set; }
    public XcTechnique Technique { get; set; }
    public int DistanceM { get; set; }

    public RelayLegResult RelayLegResult { get; set; } = null!;
}
