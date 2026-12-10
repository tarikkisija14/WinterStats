using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/teams")]
public class TeamsController
    : BaseController<TeamResponse, TeamSearchObject, TeamInsertRequest, TeamUpdateRequest>
{
    public TeamsController(ITeamService service) : base(service) { }
}
