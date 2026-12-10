namespace WinterStats.Model.Requests;

public class CompetitionEditionSearchObject : BaseSearchObject
{
    public int? CompetitionId { get; set; }
    public int? SeasonId { get; set; }
    public int? VenueId { get; set; }
}

public class CompetitionEditionInsertRequest
{
    public int CompetitionId { get; set; }
    public int SeasonId { get; set; }
    public int? VenueId { get; set; }
    public string? Name { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string? OrganizerUrl { get; set; }
    public int? DataSourceId { get; set; }
}

public class CompetitionEditionUpdateRequest
{
    public int CompetitionId { get; set; }
    public int SeasonId { get; set; }
    public int? VenueId { get; set; }
    public string? Name { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string? OrganizerUrl { get; set; }
    public int? DataSourceId { get; set; }
}
