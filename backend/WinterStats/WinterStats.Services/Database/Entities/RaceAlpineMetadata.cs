namespace WinterStats.Services.Database.Entities;

public class RaceAlpineMetadata
{
    public int Id { get; set; }
    public int RaceId { get; set; }
    public AlpineEventType EventType { get; set; }
    public int? StartGate { get; set; }
    public int? FinishGate { get; set; }
    public int? NumberOfGates { get; set; }
    public int? NumberOfDirectionChanges { get; set; }
    public int? VerticalDropM { get; set; }
    public int? CourseLengthM { get; set; }
    public decimal? StartAltitude { get; set; }
    public decimal? FinishAltitude { get; set; }

    public Race Race { get; set; } = null!;
    public ICollection<AlpineCourseProfile> CourseProfiles { get; set; } = new List<AlpineCourseProfile>();
}
