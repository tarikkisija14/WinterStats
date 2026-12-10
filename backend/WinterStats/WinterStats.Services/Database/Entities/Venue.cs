namespace WinterStats.Services.Database.Entities;

public class Venue
{
    public int Id { get; set; }
    public int CountryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? City { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public int? Altitude { get; set; }
    public string? Website { get; set; }

    public Country Country { get; set; } = null!;
    public ICollection<Hill> Hills { get; set; } = new List<Hill>();
    public ICollection<CourseProfile> CourseProfiles { get; set; } = new List<CourseProfile>();
    public ICollection<CompetitionEdition> CompetitionEditions { get; set; } = new List<CompetitionEdition>();
}
