
namespace WinterStats.Model.Requests;

public class CourseProfileSearchObject : BaseSearchObject
{
    public int? VenueId { get; set; }
    public string? Name { get; set; }
    public SurfaceType? SurfaceType { get; set; }
}

public class CourseProfileInsertRequest
{
    public int VenueId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? LengthM { get; set; }
    public int? TotalClimbM { get; set; }
    public int? MaxClimbM { get; set; }
    public int? HeightDifferenceM { get; set; }
    public SurfaceType SurfaceType { get; set; } = SurfaceType.Snow;
    public string? FisHomologationNumber { get; set; }
    public DateOnly? HomologationDate { get; set; }
}

public class CourseProfileUpdateRequest
{
    public string Name { get; set; } = string.Empty;
    public int? LengthM { get; set; }
    public int? TotalClimbM { get; set; }
    public int? MaxClimbM { get; set; }
    public int? HeightDifferenceM { get; set; }
    public SurfaceType SurfaceType { get; set; } = SurfaceType.Snow;
    public string? FisHomologationNumber { get; set; }
    public DateOnly? HomologationDate { get; set; }
}
