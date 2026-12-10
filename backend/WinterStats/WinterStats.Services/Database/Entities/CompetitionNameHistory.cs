namespace WinterStats.Services.Database.Entities;

public class CompetitionNameHistory
{
    public int Id { get; set; }
    public int CompetitionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }

    public Competition Competition { get; set; } = null!;
}
