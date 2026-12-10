namespace WinterStats.Services.Database.Entities;

public class Competition
{
    public int Id { get; set; }
    public int DisciplineId { get; set; }
    public string Name { get; set; } = string.Empty;
    public CompetitionLevel Level { get; set; }
    public string? Abbreviation { get; set; }
    public bool IsRecurring { get; set; } = true;

    public Discipline Discipline { get; set; } = null!;
    public ICollection<CompetitionEdition> Editions { get; set; } = new List<CompetitionEdition>();
    public ICollection<CompetitionNameHistory> NameHistories { get; set; } = new List<CompetitionNameHistory>();
}
