namespace WinterStats.Services.Database.Entities;

public class Team
{
    public int Id { get; set; }
    public int CountryId { get; set; }
    public int? DisciplineId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Abbreviation { get; set; }
    public string? SponsorName { get; set; }
    public bool IsNationalTeam { get; set; } = true;
    public bool IsActive { get; set; } = true;

    public Country Country { get; set; } = null!;
    public Discipline? Discipline { get; set; }
    public ICollection<TeamMember> Members { get; set; } = new List<TeamMember>();
}
