
namespace WinterStats.Model.Requests;

public class SeriesStandingSearchObject : BaseSearchObject
{
    public int? SeriesClassificationId { get; set; }
    public int? AthleteId { get; set; }
}

public class SeriesStandingInsertRequest
{
    public int SeriesClassificationId { get; set; }
    public int AthleteId { get; set; }
    public int Rank { get; set; }
    public decimal? TotalPoints { get; set; }
    public int? TotalTimeSeconds { get; set; }
    public int RacesScored { get; set; }
}

public class SeriesStandingUpdateRequest
{
    public int Rank { get; set; }
    public decimal? TotalPoints { get; set; }
    public int? TotalTimeSeconds { get; set; }
    public int RacesScored { get; set; }
}
