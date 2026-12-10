using WinterStats.Model.Enums;

namespace WinterStats.Model.Responses;

public class StartListResponse
{
    public int Id { get; set; }
    public int RaceId { get; set; }
    public StartListStatus Status { get; set; }
    public int Version { get; set; }
    public DateTime PublishedAt { get; set; }
    public string? Notes { get; set; }
}
