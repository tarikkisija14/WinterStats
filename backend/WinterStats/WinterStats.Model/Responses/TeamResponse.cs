namespace WinterStats.Model.Responses;

public class TeamResponse
{
    public int Id { get; set; }
    public int CountryId { get; set; }
    public string CountryName { get; set; } = string.Empty;
    public int? DisciplineId { get; set; }
    public string? DisciplineName { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Abbreviation { get; set; }
    public string? SponsorName { get; set; }
    public bool IsNationalTeam { get; set; }
    public bool IsActive { get; set; }
}
