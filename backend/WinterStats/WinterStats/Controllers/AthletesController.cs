using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/athletes")]
public class AthletesController
    : BaseController<AthleteResponse, AthleteSearchObject, AthleteInsertRequest, AthleteUpdateRequest>
{
    public AthletesController(IAthleteService service) : base(service) { }
}
