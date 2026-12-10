namespace WinterStats.Model.Responses;

public class SeriesStageResponse
{
    public int Id { get; set; }
    public int CompetitionSeriesEditionId { get; set; }
    public int CompetitionEditionId { get; set; }
    public int StageNumber { get; set; }
    public string? StageName { get; set; }
}
