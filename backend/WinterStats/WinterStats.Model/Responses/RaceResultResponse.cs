
namespace WinterStats.Model.Responses;

public class RaceResultResponse
{
    public int Id { get; set; }
    public int RaceId { get; set; }
    public string RaceName { get; set; } = string.Empty;
    public int AthleteId { get; set; }
    public string AthleteFirstName { get; set; } = string.Empty;
    public string AthleteLastName { get; set; } = string.Empty;
    public int? StartNumber { get; set; }
    public int? Rank { get; set; }
    public ResultStatus Status { get; set; }
    public int? TotalTimeMs { get; set; }
    public int? TimeBehindMs { get; set; }
    public decimal? Points { get; set; }
    public DataQuality DataQuality { get; set; }
}
