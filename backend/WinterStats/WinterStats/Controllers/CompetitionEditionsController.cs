using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/competition-editions")]
public class CompetitionEditionsController
    : BaseController<CompetitionEditionResponse, CompetitionEditionSearchObject, CompetitionEditionInsertRequest, CompetitionEditionUpdateRequest>
{
    public CompetitionEditionsController(ICompetitionEditionService service) : base(service) { }
}
