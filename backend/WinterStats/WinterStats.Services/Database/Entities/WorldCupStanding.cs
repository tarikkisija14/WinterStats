namespace WinterStats.Services.Database.Entities;

public class WorldCupStanding
{
    public int Id { get; set; }
    public int SeasonId { get; set; }
    public int AthleteId { get; set; }
    public int DisciplineId { get; set; }
    public Gender Gender { get; set; }
    public int Rank { get; set; }
    public int TotalPoints { get; set; }
    public int RacesScored { get; set; } = 0;
    public bool IsFinal { get; set; } = false;

    public WsSeason Season { get; set; } = null!;
    public Athlete Athlete { get; set; } = null!;
    public Discipline Discipline { get; set; } = null!;
}
