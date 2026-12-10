namespace WinterStats.Services.Database.Entities;

public class NationsCupStanding
{
    public int Id { get; set; }
    public int SeasonId { get; set; }
    public int CountryId { get; set; }
    public int DisciplineId { get; set; }
    public int Rank { get; set; }
    public int TotalPoints { get; set; }
    public bool IsFinal { get; set; } = false;

    public WsSeason Season { get; set; } = null!;
    public Country Country { get; set; } = null!;
    public Discipline Discipline { get; set; } = null!;
}
