namespace WinterStats.Services.Database.Entities;

public class ParallelDuelResult
{
    public int Id { get; set; }
    public int RaceRoundId { get; set; }
    public int AthleteAId { get; set; }
    public int AthleteBId { get; set; }
    public int? AthleteATimeMs { get; set; }
    public int? AthleteBTimeMs { get; set; }
    public int? WinnerId { get; set; }

    public RaceRound RaceRound { get; set; } = null!;
    public Athlete AthleteA { get; set; } = null!;
    public Athlete AthleteB { get; set; } = null!;
    public Athlete? Winner { get; set; }
}
