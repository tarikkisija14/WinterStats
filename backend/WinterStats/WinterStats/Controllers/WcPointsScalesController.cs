using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/wc-points-scales")]
public class WcPointsScalesController
    : BaseController<WcPointsScaleResponse, WcPointsScaleSearchObject, WcPointsScaleInsertRequest, WcPointsScaleUpdateRequest>
{
    public WcPointsScalesController(IWcPointsScaleService service) : base(service) { }
}
