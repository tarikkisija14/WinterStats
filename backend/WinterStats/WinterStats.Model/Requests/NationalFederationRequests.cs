using WinterStats.Model.SearchObjects;

namespace WinterStats.Model.Requests;

public class NationalFederationSearchObject : BaseSearchObject
{
    public string? Name { get; set; }
    public int? CountryId { get; set; }
}

public class NationalFederationInsertRequest
{
    public int CountryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Website { get; set; }
}

public class NationalFederationUpdateRequest
{
    public int CountryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Website { get; set; }
}
