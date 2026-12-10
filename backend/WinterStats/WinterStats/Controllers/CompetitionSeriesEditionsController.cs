using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/competition-series-editions")]
public class CompetitionSeriesEditionsController
    : BaseController<CompetitionSeriesEditionResponse, CompetitionSeriesEditionSearchObject, CompetitionSeriesEditionInsertRequest, CompetitionSeriesEditionUpdateRequest>
{
    public CompetitionSeriesEditionsController(ICompetitionSeriesEditionService service) : base(service) { }
}
