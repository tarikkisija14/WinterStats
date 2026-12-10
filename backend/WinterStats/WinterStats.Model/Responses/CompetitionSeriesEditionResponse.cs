using WinterStats.Model.Enums;

namespace WinterStats.Model.Responses;

public class CompetitionSeriesEditionResponse
{
    public int Id { get; set; }
    public int CompetitionSeriesId { get; set; }
    public int SeasonId { get; set; }
    public SeriesEditionStatus Status { get; set; }
    public SeriesScoringType ScoringType { get; set; }
    public string? Name { get; set; }
}
