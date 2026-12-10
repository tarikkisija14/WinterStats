using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/official-records")]
public class OfficialRecordsController
    : BaseController<OfficialRecordResponse, OfficialRecordSearchObject, OfficialRecordInsertRequest, OfficialRecordUpdateRequest>
{
    public OfficialRecordsController(IOfficialRecordService service) : base(service) { }
}
