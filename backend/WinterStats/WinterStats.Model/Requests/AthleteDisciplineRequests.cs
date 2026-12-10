
namespace WinterStats.Model.Requests;

public class AthleteDisciplineSearchObject : BaseSearchObject
{
    public int? AthleteId { get; set; }
    public int? DisciplineId { get; set; }
    public bool? IsPrimary { get; set; }
}

public class AthleteDisciplineInsertRequest
{
    public int AthleteId { get; set; }
    public int DisciplineId { get; set; }
    public bool IsPrimary { get; set; } = true;
    public DateOnly? ActiveFrom { get; set; }
    public DateOnly? ActiveTo { get; set; }
}

public class AthleteDisciplineUpdateRequest
{
    public bool IsPrimary { get; set; }
    public DateOnly? ActiveFrom { get; set; }
    public DateOnly? ActiveTo { get; set; }
}
