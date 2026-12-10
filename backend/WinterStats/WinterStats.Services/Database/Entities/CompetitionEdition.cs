namespace WinterStats.Services.Database.Entities;

public class CompetitionEdition
{
    public int Id { get; set; }
    public int CompetitionId { get; set; }
    public int SeasonId { get; set; }
    public int? VenueId { get; set; }
    public string? Name { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string? OrganizerUrl { get; set; }
    public int? DataSourceId { get; set; }

    public Competition Competition { get; set; } = null!;
    public WsSeason Season { get; set; } = null!;
    public Venue? Venue { get; set; }
    public DataSource? DataSource { get; set; }
    public ICollection<Race> Races { get; set; } = new List<Race>();
    public ICollection<SeriesStage> SeriesStages { get; set; } = new List<SeriesStage>();
}
