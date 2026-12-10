using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/team-members")]
public class TeamMembersController
    : BaseController<TeamMemberResponse, TeamMemberSearchObject, TeamMemberInsertRequest, TeamMemberUpdateRequest>
{
    public TeamMembersController(ITeamMemberService service) : base(service) { }
}
