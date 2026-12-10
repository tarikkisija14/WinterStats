using WinterStats.Model.Enums;

namespace WinterStats.Model.Requests;

public class TeamMemberSearchObject : BaseSearchObject
{
    public int? TeamId { get; set; }
    public int? AthleteId { get; set; }
    public TeamMemberRole? Role { get; set; }
}

public class TeamMemberInsertRequest
{
    public int TeamId { get; set; }
    public int AthleteId { get; set; }
    public TeamMemberRole Role { get; set; } = TeamMemberRole.Athlete;
    public DateOnly JoinedOn { get; set; }
    public DateOnly? LeftOn { get; set; }
}

public class TeamMemberUpdateRequest
{
    public TeamMemberRole Role { get; set; }
    public DateOnly JoinedOn { get; set; }
    public DateOnly? LeftOn { get; set; }
}
