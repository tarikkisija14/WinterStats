using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/race-results")]
public class RaceResultsController
    : BaseController<RaceResultResponse, RaceResultSearchObject, RaceResultInsertRequest, RaceResultUpdateRequest>
{
    public RaceResultsController(IRaceResultService service) : base(service) { }
}
