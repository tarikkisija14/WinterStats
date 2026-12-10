namespace WinterStats.Services.Database.Entities;

public class BiathlonRelayShootingStage
{
    public int Id { get; set; }
    public int BiathlonRelayLegResultId { get; set; }
    public int StageNumber { get; set; }
    public ShootingPosition Position { get; set; }
    public int HitCount { get; set; }
    public int MissCount { get; set; }
    public int ExtraCartridgesUsed { get; set; } = 0;

    public BiathlonRelayLegResult BiathlonRelayLegResult { get; set; } = null!;
}
