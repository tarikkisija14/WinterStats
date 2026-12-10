using WinterStats.Model.Enums;

namespace WinterStats.Model.Responses;

public class StartListEntryResponse
{
    public int Id { get; set; }
    public int StartListId { get; set; }
    public int AthleteId { get; set; }
    public int? StartNumber { get; set; }
    public EntryStatus EntryStatus { get; set; }
    public int? WorldCupPoints { get; set; }
    public string? Notes { get; set; }
}
