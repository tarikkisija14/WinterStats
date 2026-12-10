
namespace WinterStats.Model.Responses;

public class CourseProfileResponse
{
    public int Id { get; set; }
    public int VenueId { get; set; }
    public string VenueName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int? LengthM { get; set; }
    public int? TotalClimbM { get; set; }
    public int? MaxClimbM { get; set; }
    public int? HeightDifferenceM { get; set; }
    public SurfaceType SurfaceType { get; set; }
    public string? FisHomologationNumber { get; set; }
    public DateOnly? HomologationDate { get; set; }
}
