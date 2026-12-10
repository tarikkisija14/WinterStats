namespace WinterStats.Services.Database.Entities;

public class AthleteNationality
{
    public int Id { get; set; }
    public int AthleteId { get; set; }
    public int CountryId { get; set; }
    public DateOnly ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }
    public bool IsPrimary { get; set; } = true;

    public Athlete Athlete { get; set; } = null!;
    public Country Country { get; set; } = null!;
}
