namespace WinterStats.Services.Database.Entities;

public class BiathlonRaceResult
{
    public int Id { get; set; }
    public int RaceResultId { get; set; }
    public int? ShootingTimeMs { get; set; }
    public int? PenaltyTimeMs { get; set; }
    public int? RunningTimeMs { get; set; }
    public int TotalMisses { get; set; } = 0;
    public int? PenaltyLoops { get; set; }

    public RaceResult RaceResult { get; set; } = null!;
    public ICollection<BiathlonShootingStage> ShootingStages { get; set; } = new List<BiathlonShootingStage>();
    public ICollection<BiathlonLapTime> LapTimes { get; set; } = new List<BiathlonLapTime>();
}
