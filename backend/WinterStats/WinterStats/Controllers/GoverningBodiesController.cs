using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/governing-bodies")]
public class GoverningBodiesController
    : BaseController<GoverningBodyResponse, GoverningBodySearchObject, GoverningBodyInsertRequest, GoverningBodyUpdateRequest>
{
    public GoverningBodiesController(IGoverningBodyService service) : base(service) { }
}
