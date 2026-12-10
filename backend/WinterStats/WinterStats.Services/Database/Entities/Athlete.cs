namespace WinterStats.Services.Database.Entities;

public class Athlete
{
    public int Id { get; set; }
    public int CountryId { get; set; }
    public int? NationalFederationId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateOnly? DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public string? ProfileImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Country Country { get; set; } = null!;
    public NationalFederation? NationalFederation { get; set; }
    public ICollection<AthleteExternalId> ExternalIds { get; set; } = new List<AthleteExternalId>();
    public ICollection<AthleteNationality> Nationalities { get; set; } = new List<AthleteNationality>();
    public ICollection<AthleteDiscipline> Disciplines { get; set; } = new List<AthleteDiscipline>();
    public ICollection<TeamMember> TeamMemberships { get; set; } = new List<TeamMember>();
    public ICollection<StartListEntry> StartListEntries { get; set; } = new List<StartListEntry>();
    public ICollection<RaceResult> RaceResults { get; set; } = new List<RaceResult>();
    public ICollection<WorldCupStanding> WorldCupStandings { get; set; } = new List<WorldCupStanding>();
    public ICollection<NationsCupStanding> NationsCupStandings { get; set; } = new List<NationsCupStanding>();
    public ICollection<AthletePointsRanking> PointsRankings { get; set; } = new List<AthletePointsRanking>();
    public ICollection<OfficialRecord> OfficialRecords { get; set; } = new List<OfficialRecord>();
}
