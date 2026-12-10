namespace WinterStats.Model.Responses;

public class CountryResponse
{
    public int Id { get; set; }
    public string IocCode { get; set; } = string.Empty;
    public string Iso2Code { get; set; } = string.Empty;
    public string Iso3Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? FlagUrl { get; set; }
    public bool IsActive { get; set; }
}
