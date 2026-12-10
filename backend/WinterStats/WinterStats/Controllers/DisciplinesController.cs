using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/disciplines")]
public class DisciplinesController
    : BaseController<DisciplineResponse, DisciplineSearchObject, DisciplineInsertRequest, DisciplineUpdateRequest>
{
    public DisciplinesController(IDisciplineService service) : base(service) { }
}
