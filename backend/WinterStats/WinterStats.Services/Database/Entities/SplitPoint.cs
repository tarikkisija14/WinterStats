namespace WinterStats.Services.Database.Entities;

public class SplitPoint
{
    public int Id { get; set; }
    public int CourseProfileId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DistanceFromStartM { get; set; }
    public int OrderIndex { get; set; }

    public CourseProfile CourseProfile { get; set; } = null!;
    public ICollection<XcSplitTime> SplitTimes { get; set; } = new List<XcSplitTime>();
}
