namespace WinterStats.Services.Database.Entities;

public class AthletePointsRanking
{
    public int Id { get; set; }
    public int AthleteId { get; set; }
    public int SeasonId { get; set; }
    public int DisciplineId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public int Rank { get; set; }
    public int Points { get; set; }
    public bool IsFinal { get; set; } = false;

    public Athlete Athlete { get; set; } = null!;
    public WsSeason Season { get; set; } = null!;
    public Discipline Discipline { get; set; } = null!;
}
