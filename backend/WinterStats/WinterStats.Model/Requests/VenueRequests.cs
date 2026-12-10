using WinterStats.Model.SearchObjects;

namespace WinterStats.Model.Requests;

public class VenueSearchObject : BaseSearchObject
{
    public string? Name { get; set; }
    public int? CountryId { get; set; }
}

public class VenueInsertRequest
{
    public int CountryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? City { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public int? Altitude { get; set; }
    public string? Website { get; set; }
}

public class VenueUpdateRequest
{
    public int CountryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? City { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public int? Altitude { get; set; }
    public string? Website { get; set; }
}
