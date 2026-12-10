using WinterStats.Model.Enums;

namespace WinterStats.Model.Responses;

public class SeriesClassificationResponse
{
    public int Id { get; set; }
    public int CompetitionSeriesEditionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public Gender? Gender { get; set; }
    public string? Description { get; set; }
}
