using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/athlete-disciplines")]
public class AthleteDisciplinesController
    : BaseController<AthleteDisciplineResponse, AthleteDisciplineSearchObject, AthleteDisciplineInsertRequest, AthleteDisciplineUpdateRequest>
{
    public AthleteDisciplinesController(IAthleteDisciplineService service) : base(service) { }
}
