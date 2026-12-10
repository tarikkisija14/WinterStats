
namespace WinterStats.Model.Requests;

public class CompetitionSeriesSearchObject : BaseSearchObject
{
    public string? Name { get; set; }
    public int? DisciplineId { get; set; }
    public SeriesType? SeriesType { get; set; }
}

public class CompetitionSeriesInsertRequest
{
    public int DisciplineId { get; set; }
    public string Name { get; set; } = string.Empty;
    public SeriesType SeriesType { get; set; }
    public string? Abbreviation { get; set; }
    public bool IsRecurring { get; set; } = true;
}

public class CompetitionSeriesUpdateRequest
{
    public int DisciplineId { get; set; }
    public string Name { get; set; } = string.Empty;
    public SeriesType SeriesType { get; set; }
    public string? Abbreviation { get; set; }
    public bool IsRecurring { get; set; } = true;
}
