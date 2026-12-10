using WinterStats.Model.SearchObjects;

namespace WinterStats.Model.Requests;

public class NationsCupStandingSearchObject : BaseSearchObject
{
    public int? SeasonId { get; set; }
    public int? DisciplineId { get; set; }
}

public class NationsCupStandingInsertRequest
{
    public int SeasonId { get; set; }
    public int DisciplineId { get; set; }
    public int CountryId { get; set; }
    public int Rank { get; set; }
    public decimal TotalPoints { get; set; }
    public bool IsOfficial { get; set; }
    public DateOnly? SnapshotDate { get; set; }
}

public class NationsCupStandingUpdateRequest
{
    public int Rank { get; set; }
    public decimal TotalPoints { get; set; }
    public bool IsOfficial { get; set; }
    public DateOnly? SnapshotDate { get; set; }
}
