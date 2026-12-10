namespace WinterStats.Model.Responses;

public class GoverningBodyResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Website { get; set; }
    public string? CountryIso3 { get; set; }
}
