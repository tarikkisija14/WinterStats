using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/nations-cup-standings")]
public class NationsCupStandingsController
    : BaseController<NationsCupStandingResponse, NationsCupStandingSearchObject, NationsCupStandingInsertRequest, NationsCupStandingUpdateRequest>
{
    public NationsCupStandingsController(INationsCupStandingService service) : base(service) { }
}
