
namespace WinterStats.Model.Requests;

public class CompetitionSearchObject : BaseSearchObject
{
    public string? Name { get; set; }
    public int? DisciplineId { get; set; }
    public CompetitionLevel? Level { get; set; }
}

public class CompetitionInsertRequest
{
    public int DisciplineId { get; set; }
    public string Name { get; set; } = string.Empty;
    public CompetitionLevel Level { get; set; }
    public string? Abbreviation { get; set; }
    public bool IsRecurring { get; set; } = true;
}

public class CompetitionUpdateRequest
{
    public int DisciplineId { get; set; }
    public string Name { get; set; } = string.Empty;
    public CompetitionLevel Level { get; set; }
    public string? Abbreviation { get; set; }
    public bool IsRecurring { get; set; } = true;
}
