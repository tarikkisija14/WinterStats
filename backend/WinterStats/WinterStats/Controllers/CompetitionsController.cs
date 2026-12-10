using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/competitions")]
public class CompetitionsController
    : BaseController<CompetitionResponse, CompetitionSearchObject, CompetitionInsertRequest, CompetitionUpdateRequest>
{
    public CompetitionsController(ICompetitionService service) : base(service) { }
}
