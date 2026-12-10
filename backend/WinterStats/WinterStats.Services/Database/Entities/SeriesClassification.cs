namespace WinterStats.Services.Database.Entities;

public class SeriesClassification
{
    public int Id { get; set; }
    public int CompetitionSeriesEditionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public Gender? Gender { get; set; }
    public string? Description { get; set; }

    public CompetitionSeriesEdition CompetitionSeriesEdition { get; set; } = null!;
    public ICollection<SeriesStanding> Standings { get; set; } = new List<SeriesStanding>();
}
