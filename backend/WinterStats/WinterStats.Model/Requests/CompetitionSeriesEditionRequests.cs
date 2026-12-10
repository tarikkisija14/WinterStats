using WinterStats.Model.Enums;

namespace WinterStats.Model.Requests;

public class CompetitionSeriesEditionSearchObject : BaseSearchObject
{
    public int? CompetitionSeriesId { get; set; }
    public int? SeasonId { get; set; }
    public SeriesEditionStatus? Status { get; set; }
}

public class CompetitionSeriesEditionInsertRequest
{
    public int CompetitionSeriesId { get; set; }
    public int SeasonId { get; set; }
    public SeriesEditionStatus Status { get; set; } = SeriesEditionStatus.Planned;
    public SeriesScoringType ScoringType { get; set; } = SeriesScoringType.Points;
    public string? Name { get; set; }
}

public class CompetitionSeriesEditionUpdateRequest
{
    public SeriesEditionStatus Status { get; set; }
    public SeriesScoringType ScoringType { get; set; }
    public string? Name { get; set; }
}
