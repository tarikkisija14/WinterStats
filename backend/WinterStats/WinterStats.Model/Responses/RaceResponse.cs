
namespace WinterStats.Model.Responses;

public class RaceResponse
{
    public int Id { get; set; }
    public int CompetitionEditionId { get; set; }
    public string CompetitionEditionName { get; set; } = string.Empty;
    public int? AgeCategoryId { get; set; }
    public string? AgeCategoryName { get; set; }
    public string Name { get; set; } = string.Empty;
    public Gender Gender { get; set; }
    public DateTime? ScheduledAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
    public RaceStatus Status { get; set; }
    public SurfaceType SurfaceType { get; set; }
    public int? DataSourceId { get; set; }
    public DataQuality DataQuality { get; set; }
    public string? Notes { get; set; }
}
