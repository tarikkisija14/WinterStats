namespace WinterStats.Model.Responses;

public class NationsCupStandingResponse
{
    public int Id { get; set; }
    public int SeasonId { get; set; }
    public int DisciplineId { get; set; }
    public int CountryId { get; set; }
    public string CountryName { get; set; } = string.Empty;
    public int Rank { get; set; }
    public decimal TotalPoints { get; set; }
    public bool IsOfficial { get; set; }
    public DateOnly? SnapshotDate { get; set; }
}
