using WinterStats.Model.SearchObjects;

namespace WinterStats.Model.Requests;

public class CountrySearchObject : BaseSearchObject
{
    public string? Name { get; set; }
    public string? Code { get; set; }
    public bool? IsActive { get; set; }
}

public class CountryInsertRequest
{
    public string IocCode { get; set; } = string.Empty;
    public string Iso2Code { get; set; } = string.Empty;
    public string Iso3Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? FlagUrl { get; set; }
}

public class CountryUpdateRequest
{
    public string Name { get; set; } = string.Empty;
    public string? FlagUrl { get; set; }
    public bool IsActive { get; set; } = true;
}
