namespace WinterStats.Services.Database.Entities;

public class RaceSjMetadata
{
    public int Id { get; set; }
    public int RaceId { get; set; }
    public int HillId { get; set; }
    public SjEventType EventType { get; set; }
    public int? NumberOfJumps { get; set; }
    public int? StartGate { get; set; }

    public Race Race { get; set; } = null!;
    public Hill Hill { get; set; } = null!;
}
