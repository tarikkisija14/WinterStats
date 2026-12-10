using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/national-federations")]
public class NationalFederationsController
    : BaseController<NationalFederationResponse, NationalFederationSearchObject, NationalFederationInsertRequest, NationalFederationUpdateRequest>
{
    public NationalFederationsController(INationalFederationService service) : base(service) { }
}
