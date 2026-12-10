namespace WinterStats.Services.Database.Entities;

public class TeamMember
{
    public int Id { get; set; }
    public int TeamId { get; set; }
    public int AthleteId { get; set; }
    public TeamMemberRole Role { get; set; } = TeamMemberRole.Athlete;
    public DateOnly JoinedOn { get; set; }
    public DateOnly? LeftOn { get; set; }

    public Team Team { get; set; } = null!;
    public Athlete Athlete { get; set; } = null!;
}
