namespace WinterStats.Services.Database.Entities;

public class AlpineCourseProfile
{
    public int Id { get; set; }
    public int RaceAlpineMetadataId { get; set; }
    public RoundType RoundType { get; set; }
    public int? StartGate { get; set; }
    public int? NumberOfGates { get; set; }
    public int? NumberOfDirectionChanges { get; set; }
    public int? VerticalDropM { get; set; }
    public int? CourseLengthM { get; set; }

    public RaceAlpineMetadata RaceAlpineMetadata { get; set; } = null!;
}
