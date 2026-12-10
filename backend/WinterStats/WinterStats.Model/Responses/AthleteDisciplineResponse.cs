namespace WinterStats.Model.Responses;

public class AthleteDisciplineResponse
{
    public int Id { get; set; }
    public int AthleteId { get; set; }
    public int DisciplineId { get; set; }
    public bool IsPrimary { get; set; }
    public DateOnly? ActiveFrom { get; set; }
    public DateOnly? ActiveTo { get; set; }
}
