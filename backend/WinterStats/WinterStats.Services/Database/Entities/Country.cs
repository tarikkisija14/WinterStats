namespace WinterStats.Services.Database.Entities;

public class Country
{
    public int Id { get; set; }
    public string IocCode { get; set; } = string.Empty;
    public string Iso2Code { get; set; } = string.Empty;
    public string Iso3Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? FlagUrl { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Athlete> Athletes { get; set; } = new List<Athlete>();
    public ICollection<AthleteNationality> AthleteNationalities { get; set; } = new List<AthleteNationality>();
    public ICollection<NationalFederation> NationalFederations { get; set; } = new List<NationalFederation>();
    public ICollection<Venue> Venues { get; set; } = new List<Venue>();
    public ICollection<Team> Teams { get; set; } = new List<Team>();
}
