using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/races")]
public class RacesController
    : BaseController<RaceResponse, RaceSearchObject, RaceInsertRequest, RaceUpdateRequest>
{
    public RacesController(IRaceService service) : base(service) { }
}
