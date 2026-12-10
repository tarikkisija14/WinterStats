namespace WinterStats.Model.Responses;

public class AthleteNationalityResponse
{
    public int Id { get; set; }
    public int AthleteId { get; set; }
    public int CountryId { get; set; }
    public DateOnly ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }
    public bool IsPrimary { get; set; }
}
