namespace WinterStats.Services.Database.Entities;

public class Race
{
    public int Id { get; set; }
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

    public CompetitionEdition CompetitionEdition { get; set; } = null!;
    public AgeCategory? AgeCategory { get; set; }
    public DataSource? DataSource { get; set; }
    public RaceWeather? RaceWeather { get; set; }
    public RaceAlpineMetadata? AlpineMetadata { get; set; }
    public RaceXcMetadata? XcMetadata { get; set; }
    public RaceSjMetadata? SjMetadata { get; set; }
    public RaceBiathlonMetadata? BiathlonMetadata { get; set; }
    public RaceNcMetadata? NcMetadata { get; set; }
    public ICollection<RaceRound> Rounds { get; set; } = new List<RaceRound>();
    public ICollection<StartList> StartLists { get; set; } = new List<StartList>();
    public ICollection<RaceResult> Results { get; set; } = new List<RaceResult>();
    public ICollection<RelayRaceResult> RelayResults { get; set; } = new List<RelayRaceResult>();
}
