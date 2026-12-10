
namespace WinterStats.Model.Requests;

public class AthleteNationalitySearchObject : BaseSearchObject
{
    public int? AthleteId { get; set; }
    public int? CountryId { get; set; }
    public bool? IsPrimary { get; set; }
}

public class AthleteNationalityInsertRequest
{
    public int AthleteId { get; set; }
    public int CountryId { get; set; }
    public DateOnly ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }
    public bool IsPrimary { get; set; } = true;
}

public class AthleteNationalityUpdateRequest
{
    public DateOnly ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }
    public bool IsPrimary { get; set; }
}
