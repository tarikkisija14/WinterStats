namespace WinterStats.Services.Database.Entities;

public class GoverningBody
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Website { get; set; }
    public string? CountryIso3 { get; set; }
}
