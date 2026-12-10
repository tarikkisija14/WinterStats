namespace WinterStats.Services.Database.Entities;

public class BiathlonRelayLegResult
{
    public int Id { get; set; }
    public int RelayLegResultId { get; set; }
    public int TotalMisses { get; set; } = 0;
    public int ExtraCartridgesUsed { get; set; } = 0;
    public int? RunningTimeMs { get; set; }
    public int? PenaltyLoopTimeMs { get; set; }

    public RelayLegResult RelayLegResult { get; set; } = null!;
    public ICollection<BiathlonRelayShootingStage> ShootingStages { get; set; } = new List<BiathlonRelayShootingStage>();
}
