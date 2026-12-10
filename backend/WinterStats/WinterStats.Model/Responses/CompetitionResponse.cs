
namespace WinterStats.Model.Responses;

public class CompetitionResponse
{
    public int Id { get; set; }
    public int DisciplineId { get; set; }
    public string DisciplineName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public CompetitionLevel Level { get; set; }
    public string? Abbreviation { get; set; }
    public bool IsRecurring { get; set; }
}
