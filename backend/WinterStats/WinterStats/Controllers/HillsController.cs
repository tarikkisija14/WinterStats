using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/hills")]
public class HillsController
    : BaseController<HillResponse, HillSearchObject, HillInsertRequest, HillUpdateRequest>
{
    public HillsController(IHillService service) : base(service) { }
}
