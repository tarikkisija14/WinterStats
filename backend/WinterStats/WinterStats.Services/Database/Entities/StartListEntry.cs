namespace WinterStats.Services.Database.Entities;

public class StartListEntry
{
    public int Id { get; set; }
    public int StartListId { get; set; }
    public int AthleteId { get; set; }
    public int? StartNumber { get; set; }
    public EntryStatus EntryStatus { get; set; } = EntryStatus.Entered;
    public int? WorldCupPoints { get; set; }
    public string? Notes { get; set; }

    public StartList StartList { get; set; } = null!;
    public Athlete Athlete { get; set; } = null!;
}
