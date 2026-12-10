using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/seasons")]
public class SeasonsController
    : BaseController<WsSeasonResponse, WsSeasonSearchObject, WsSeasonInsertRequest, WsSeasonUpdateRequest>
{
    public SeasonsController(IWsSeasonService service) : base(service) { }
}
