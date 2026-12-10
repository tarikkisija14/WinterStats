namespace WinterStats.Services.Database.Entities;

public class RaceBiathlonMetadata
{
    public int Id { get; set; }
    public int RaceId { get; set; }
    public BiathlonFormat Format { get; set; }
    public int? DistanceM { get; set; }
    public int? NumberOfShootingStages { get; set; }
    public int? NumberOfLaps { get; set; }
    public int? PenaltyLoopLengthM { get; set; }
    public int? PursuitSourceRaceId { get; set; }

    public Race Race { get; set; } = null!;
    public Race? PursuitSourceRace { get; set; }
}
