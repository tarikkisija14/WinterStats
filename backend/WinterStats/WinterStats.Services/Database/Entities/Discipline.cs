namespace WinterStats.Services.Database.Entities;

public class Discipline
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public DisciplineVariant Variant { get; set; } = DisciplineVariant.Standard;
    public string? GoverningBodyCode { get; set; }

    public ICollection<AthleteDiscipline> AthleteDisciplines { get; set; } = new List<AthleteDiscipline>();
    public ICollection<Competition> Competitions { get; set; } = new List<Competition>();
    public ICollection<CompetitionSeries> CompetitionSeries { get; set; } = new List<CompetitionSeries>();
}
