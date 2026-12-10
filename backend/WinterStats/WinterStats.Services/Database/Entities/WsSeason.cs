namespace WinterStats.Services.Database.Entities;

public class WsSeason
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public SeasonType SeasonType { get; set; } = SeasonType.Winter;
    public int StartYear { get; set; }
    public int EndYear { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public ICollection<CompetitionEdition> CompetitionEditions { get; set; } = new List<CompetitionEdition>();
    public ICollection<CompetitionSeriesEdition> CompetitionSeriesEditions { get; set; } = new List<CompetitionSeriesEdition>();
    public ICollection<WorldCupStanding> WorldCupStandings { get; set; } = new List<WorldCupStanding>();
    public ICollection<NationsCupStanding> NationsCupStandings { get; set; } = new List<NationsCupStanding>();
    public ICollection<WcPointsScale> WcPointsScales { get; set; } = new List<WcPointsScale>();
}
