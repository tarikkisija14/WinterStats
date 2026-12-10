namespace WinterStats.Services.Database.Entities;

public class RaceXcMetadata
{
    public int Id { get; set; }
    public int RaceId { get; set; }
    public XcFormat Format { get; set; }
    public XcTechnique Technique { get; set; }
    public int? DistanceM { get; set; }
    public int? NumberOfLaps { get; set; }
    public int? CourseProfileId { get; set; }

    public Race Race { get; set; } = null!;
    public CourseProfile? CourseProfile { get; set; }
}
