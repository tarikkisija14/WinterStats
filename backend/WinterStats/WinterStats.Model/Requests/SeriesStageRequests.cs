
namespace WinterStats.Model.Requests;

public class SeriesStageSearchObject : BaseSearchObject
{
    public int? CompetitionSeriesEditionId { get; set; }
    public int? CompetitionEditionId { get; set; }
}

public class SeriesStageInsertRequest
{
    public int CompetitionSeriesEditionId { get; set; }
    public int CompetitionEditionId { get; set; }
    public int StageNumber { get; set; }
    public string? StageName { get; set; }
}

public class SeriesStageUpdateRequest
{
    public int StageNumber { get; set; }
    public string? StageName { get; set; }
}
