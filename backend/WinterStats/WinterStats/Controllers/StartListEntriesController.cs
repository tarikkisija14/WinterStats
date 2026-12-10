using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/start-list-entries")]
public class StartListEntriesController
    : BaseController<StartListEntryResponse, StartListEntrySearchObject, StartListEntryInsertRequest, StartListEntryUpdateRequest>
{
    public StartListEntriesController(IStartListEntryService service) : base(service) { }
}
