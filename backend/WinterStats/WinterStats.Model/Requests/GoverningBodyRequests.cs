using WinterStats.Model.SearchObjects;

namespace WinterStats.Model.Requests;

public class GoverningBodySearchObject : BaseSearchObject
{
    public string? Name { get; set; }
    public string? Code { get; set; }
}

public class GoverningBodyInsertRequest
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Website { get; set; }
    public string? CountryIso3 { get; set; }
}

public class GoverningBodyUpdateRequest
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Website { get; set; }
    public string? CountryIso3 { get; set; }
}
