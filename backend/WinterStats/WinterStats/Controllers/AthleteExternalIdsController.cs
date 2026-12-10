using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/athlete-external-ids")]
public class AthleteExternalIdsController
    : BaseController<AthleteExternalIdResponse, AthleteExternalIdSearchObject, AthleteExternalIdInsertRequest, AthleteExternalIdUpdateRequest>
{
    public AthleteExternalIdsController(IAthleteExternalIdService service) : base(service) { }
}
