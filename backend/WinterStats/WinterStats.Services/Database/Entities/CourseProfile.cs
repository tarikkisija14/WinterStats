namespace WinterStats.Services.Database.Entities;

public class CourseProfile
{
    public int Id { get; set; }
    public int VenueId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? LengthM { get; set; }
    public int? TotalClimbM { get; set; }
    public int? MaxClimbM { get; set; }
    public int? HeightDifferenceM { get; set; }
    public SurfaceType SurfaceType { get; set; } = SurfaceType.Snow;
    public string? FisHomologationNumber { get; set; }
    public DateOnly? HomologationDate { get; set; }

    public Venue Venue { get; set; } = null!;
    public ICollection<RaceXcMetadata> RaceXcMetadatas { get; set; } = new List<RaceXcMetadata>();
    public ICollection<SplitPoint> SplitPoints { get; set; } = new List<SplitPoint>();
}
