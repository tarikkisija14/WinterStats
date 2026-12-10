namespace WinterStats.Services.Database.Entities;

public class BiathlonShotDetail
{
    public int Id { get; set; }
    public int BiathlonShootingStageId { get; set; }
    public int ShotNumber { get; set; }
    public ShotResult Result { get; set; }

    public BiathlonShootingStage BiathlonShootingStage { get; set; } = null!;
}
