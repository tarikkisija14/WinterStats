using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/athlete-nationalities")]
public class AthleteNationalitiesController
    : BaseController<AthleteNationalityResponse, AthleteNationalitySearchObject, AthleteNationalityInsertRequest, AthleteNationalityUpdateRequest>
{
    public AthleteNationalitiesController(IAthleteNationalityService service) : base(service) { }
}
