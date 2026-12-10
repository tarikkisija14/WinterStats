using WinterStats.Model.Enums;

namespace WinterStats.Model.Responses;

public class TeamMemberResponse
{
    public int Id { get; set; }
    public int TeamId { get; set; }
    public int AthleteId { get; set; }
    public TeamMemberRole Role { get; set; }
    public DateOnly JoinedOn { get; set; }
    public DateOnly? LeftOn { get; set; }
}
