
namespace WinterStats.Model.Requests;

public class RaceResultSearchObject : BaseSearchObject
{
    public int? RaceId { get; set; }
    public int? AthleteId { get; set; }
    public ResultStatus? Status { get; set; }
}

public class RaceResultInsertRequest
{
    public int RaceId { get; set; }
    public int AthleteId { get; set; }
    public int? StartNumber { get; set; }
    public int? Rank { get; set; }
    public ResultStatus Status { get; set; } = ResultStatus.Finished;
    public int? TotalTimeMs { get; set; }
    public int? TimeBehindMs { get; set; }
    public decimal? Points { get; set; }
    public DataQuality DataQuality { get; set; } = DataQuality.Unknown;
}

public class RaceResultUpdateRequest
{
    public int RaceId { get; set; }
    public int AthleteId { get; set; }
    public int? StartNumber { get; set; }
    public int? Rank { get; set; }
    public ResultStatus Status { get; set; } = ResultStatus.Finished;
    public int? TotalTimeMs { get; set; }
    public int? TimeBehindMs { get; set; }
    public decimal? Points { get; set; }
    public DataQuality DataQuality { get; set; } = DataQuality.Unknown;
}
