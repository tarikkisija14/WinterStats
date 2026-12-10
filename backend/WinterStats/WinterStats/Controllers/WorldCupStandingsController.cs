using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/world-cup-standings")]
public class WorldCupStandingsController
    : BaseController<WorldCupStandingResponse, WorldCupStandingSearchObject, WorldCupStandingInsertRequest, WorldCupStandingUpdateRequest>
{
    public WorldCupStandingsController(IWorldCupStandingService service) : base(service) { }
}
