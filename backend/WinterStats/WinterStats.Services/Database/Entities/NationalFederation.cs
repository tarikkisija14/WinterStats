namespace WinterStats.Services.Database.Entities;

public class NationalFederation
{
    public int Id { get; set; }
    public int CountryId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Website { get; set; }

    public Country Country { get; set; } = null!;
    public ICollection<Athlete> Athletes { get; set; } = new List<Athlete>();
}
