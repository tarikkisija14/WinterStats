
namespace WinterStats.Model.Requests;

public class RaceSearchObject : BaseSearchObject
{
    public int? CompetitionEditionId { get; set; }
    public string? Name { get; set; }
    public Gender? Gender { get; set; }
    public RaceStatus? Status { get; set; }
    public int? AgeCategoryId { get; set; }
}

public class RaceInsertRequest
{
    public int CompetitionEditionId { get; set; }
    public int? AgeCategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public Gender Gender { get; set; }
    public DateTime? ScheduledAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
    public RaceStatus Status { get; set; } = RaceStatus.Scheduled;
    public SurfaceType SurfaceType { get; set; } = SurfaceType.Snow;
    public int? DataSourceId { get; set; }
    public DataQuality DataQuality { get; set; } = DataQuality.Unknown;
    public string? Notes { get; set; }
}

public class RaceUpdateRequest
{
    public int CompetitionEditionId { get; set; }
    public int? AgeCategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public Gender Gender { get; set; }
    public DateTime? ScheduledAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
    public RaceStatus Status { get; set; } = RaceStatus.Scheduled;
    public SurfaceType SurfaceType { get; set; } = SurfaceType.Snow;
    public int? DataSourceId { get; set; }
    public DataQuality DataQuality { get; set; } = DataQuality.Unknown;
    public string? Notes { get; set; }
}
