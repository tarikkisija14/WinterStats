using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/start-lists")]
public class StartListsController
    : BaseController<StartListResponse, StartListSearchObject, StartListInsertRequest, StartListUpdateRequest>
{
    public StartListsController(IStartListService service) : base(service) { }
}
