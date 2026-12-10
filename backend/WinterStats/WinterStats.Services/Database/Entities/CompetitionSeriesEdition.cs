namespace WinterStats.Services.Database.Entities;

public class CompetitionSeriesEdition
{
    public int Id { get; set; }
    public int CompetitionSeriesId { get; set; }
    public int SeasonId { get; set; }
    public SeriesEditionStatus Status { get; set; } = SeriesEditionStatus.Planned;
    public SeriesScoringType ScoringType { get; set; } = SeriesScoringType.Points;
    public string? Name { get; set; }

    public CompetitionSeries CompetitionSeries { get; set; } = null!;
    public WsSeason Season { get; set; } = null!;
    public ICollection<SeriesStage> Stages { get; set; } = new List<SeriesStage>();
    public ICollection<SeriesClassification> Classifications { get; set; } = new List<SeriesClassification>();
}
