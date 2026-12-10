namespace WinterStats.Services.Database.Entities;

public class AthleteDiscipline
{
    public int Id { get; set; }
    public int AthleteId { get; set; }
    public int DisciplineId { get; set; }
    public bool IsPrimary { get; set; } = true;
    public DateOnly? ActiveFrom { get; set; }
    public DateOnly? ActiveTo { get; set; }

    public Athlete Athlete { get; set; } = null!;
    public Discipline Discipline { get; set; } = null!;
}
