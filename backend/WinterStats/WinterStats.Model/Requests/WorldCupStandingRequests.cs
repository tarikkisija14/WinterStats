
namespace WinterStats.Model.Requests;

public class WorldCupStandingSearchObject : BaseSearchObject
{
    public int? SeasonId { get; set; }
    public int? AthleteId { get; set; }
    public int? DisciplineId { get; set; }
    public Gender? Gender { get; set; }
    public bool? IsFinal { get; set; }
}

public class WorldCupStandingInsertRequest
{
    public int SeasonId { get; set; }
    public int AthleteId { get; set; }
    public int DisciplineId { get; set; }
    public Gender Gender { get; set; }
    public int Rank { get; set; }
    public int TotalPoints { get; set; }
    public int RacesScored { get; set; } = 0;
    public bool IsFinal { get; set; } = false;
}

public class WorldCupStandingUpdateRequest
{
    public int SeasonId { get; set; }
    public int AthleteId { get; set; }
    public int DisciplineId { get; set; }
    public Gender Gender { get; set; }
    public int Rank { get; set; }
    public int TotalPoints { get; set; }
    public int RacesScored { get; set; } = 0;
    public bool IsFinal { get; set; } = false;
}
