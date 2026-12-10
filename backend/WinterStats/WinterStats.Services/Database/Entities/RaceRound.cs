namespace WinterStats.Services.Database.Entities;

public class RaceRound
{
    public int Id { get; set; }
    public int RaceId { get; set; }
    public RoundType RoundType { get; set; }
    public int RoundNumber { get; set; }
    public DateTime? ScheduledAt { get; set; }
    public RaceStatus Status { get; set; } = RaceStatus.Scheduled;

    public Race Race { get; set; } = null!;
    public ICollection<RaceRoundResult> RoundResults { get; set; } = new List<RaceRoundResult>();
}
