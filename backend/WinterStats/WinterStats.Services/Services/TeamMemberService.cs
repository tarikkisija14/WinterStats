using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class TeamMemberService
    : BaseCRUDService<TeamMember, TeamMemberResponse, TeamMemberSearchObject, TeamMemberInsertRequest, TeamMemberUpdateRequest>,
      ITeamMemberService
{
    public TeamMemberService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<TeamMember> ApplyFilter(IQueryable<TeamMember> query, TeamMemberSearchObject search)
    {
        if (search.TeamId.HasValue)
            query = query.Where(x => x.TeamId == search.TeamId.Value);
        if (search.AthleteId.HasValue)
            query = query.Where(x => x.AthleteId == search.AthleteId.Value);
        if (search.Role.HasValue)
            query = query.Where(x => x.Role == search.Role.Value);
        return query.OrderByDescending(x => x.JoinedOn);
    }
}
