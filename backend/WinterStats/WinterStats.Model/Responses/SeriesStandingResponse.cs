namespace WinterStats.Model.Responses;

public class SeriesStandingResponse
{
    public int Id { get; set; }
    public int SeriesClassificationId { get; set; }
    public int AthleteId { get; set; }
    public int Rank { get; set; }
    public decimal? TotalPoints { get; set; }
    public int? TotalTimeSeconds { get; set; }
    public int RacesScored { get; set; }
}
