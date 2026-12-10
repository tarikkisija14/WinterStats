namespace WinterStats.Services.Database.Entities;

public class BiathlonShootingStage
{
    public int Id { get; set; }
    public int BiathlonRaceResultId { get; set; }
    public int StageNumber { get; set; }
    public ShootingPosition Position { get; set; }
    public int? ShootingTimeMs { get; set; }
    public int HitCount { get; set; }
    public int MissCount { get; set; }

    public BiathlonRaceResult BiathlonRaceResult { get; set; } = null!;
    public ICollection<BiathlonShotDetail> ShotDetails { get; set; } = new List<BiathlonShotDetail>();
}
