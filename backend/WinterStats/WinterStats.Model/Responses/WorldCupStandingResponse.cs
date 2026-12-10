
namespace WinterStats.Model.Responses;

public class WorldCupStandingResponse
{
    public int Id { get; set; }
    public int SeasonId { get; set; }
    public string SeasonName { get; set; } = string.Empty;
    public int AthleteId { get; set; }
    public string AthleteFirstName { get; set; } = string.Empty;
    public string AthleteLastName { get; set; } = string.Empty;
    public int DisciplineId { get; set; }
    public string DisciplineName { get; set; } = string.Empty;
    public Gender Gender { get; set; }
    public int Rank { get; set; }
    public int TotalPoints { get; set; }
    public int RacesScored { get; set; }
    public bool IsFinal { get; set; }
}
