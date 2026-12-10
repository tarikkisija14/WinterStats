namespace WinterStats.Services.Database.Entities;

public class SeriesStage
{
    public int Id { get; set; }
    public int CompetitionSeriesEditionId { get; set; }
    public int CompetitionEditionId { get; set; }
    public int StageNumber { get; set; }
    public string? StageName { get; set; }

    public CompetitionSeriesEdition CompetitionSeriesEdition { get; set; } = null!;
    public CompetitionEdition CompetitionEdition { get; set; } = null!;
}
