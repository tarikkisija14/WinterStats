namespace WinterStats.Model.Requests;

public class TeamSearchObject : BaseSearchObject
{
    public string? Name { get; set; }
    public int? CountryId { get; set; }
    public int? DisciplineId { get; set; }
    public bool? IsNationalTeam { get; set; }
    public bool? IsActive { get; set; }
}

public class TeamInsertRequest
{
    public int CountryId { get; set; }
    public int? DisciplineId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Abbreviation { get; set; }
    public string? SponsorName { get; set; }
    public bool IsNationalTeam { get; set; } = true;
    public bool IsActive { get; set; } = true;
}

public class TeamUpdateRequest
{
    public int CountryId { get; set; }
    public int? DisciplineId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Abbreviation { get; set; }
    public string? SponsorName { get; set; }
    public bool IsNationalTeam { get; set; } = true;
    public bool IsActive { get; set; } = true;
}
