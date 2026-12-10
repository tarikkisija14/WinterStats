namespace WinterStats.Services.Database.Entities;

public class WcPointsScale
{
    public int Id { get; set; }
    public int SeasonId { get; set; }
    public int DisciplineId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public int Rank { get; set; }
    public int Points { get; set; }

    public WsSeason Season { get; set; } = null!;
    public Discipline Discipline { get; set; } = null!;
}
