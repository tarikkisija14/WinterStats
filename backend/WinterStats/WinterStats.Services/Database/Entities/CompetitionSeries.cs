namespace WinterStats.Services.Database.Entities;

public class CompetitionSeries
{
    public int Id { get; set; }
    public int DisciplineId { get; set; }
    public string Name { get; set; } = string.Empty;
    public SeriesType SeriesType { get; set; }
    public string? Abbreviation { get; set; }
    public bool IsRecurring { get; set; } = true;

    public Discipline Discipline { get; set; } = null!;
    public ICollection<CompetitionSeriesEdition> Editions { get; set; } = new List<CompetitionSeriesEdition>();
}
