using WinterStats.Model.Enums;

namespace WinterStats.Model.Requests;

public class SeriesClassificationSearchObject : BaseSearchObject
{
    public int? CompetitionSeriesEditionId { get; set; }
    public Gender? Gender { get; set; }
}

public class SeriesClassificationInsertRequest
{
    public int CompetitionSeriesEditionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public Gender? Gender { get; set; }
    public string? Description { get; set; }
}

public class SeriesClassificationUpdateRequest
{
    public string Name { get; set; } = string.Empty;
    public Gender? Gender { get; set; }
    public string? Description { get; set; }
}
