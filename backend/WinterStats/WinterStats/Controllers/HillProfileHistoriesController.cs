using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/hill-profile-histories")]
public class HillProfileHistoriesController
    : BaseController<HillProfileHistoryResponse, HillProfileHistorySearchObject, HillProfileHistoryInsertRequest, HillProfileHistoryUpdateRequest>
{
    public HillProfileHistoriesController(IHillProfileHistoryService service) : base(service) { }
}
