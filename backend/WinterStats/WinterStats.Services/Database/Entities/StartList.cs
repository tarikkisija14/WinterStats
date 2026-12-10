namespace WinterStats.Services.Database.Entities;

public class StartList
{
    public int Id { get; set; }
    public int RaceId { get; set; }
    public StartListStatus Status { get; set; } = StartListStatus.Provisional;
    public int Version { get; set; } = 1;
    public DateTime PublishedAt { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }

    public Race Race { get; set; } = null!;
    public ICollection<StartListEntry> Entries { get; set; } = new List<StartListEntry>();
}
