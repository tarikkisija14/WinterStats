using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/competition-series")]
public class CompetitionSeriesController
    : BaseController<CompetitionSeriesResponse, CompetitionSeriesSearchObject, CompetitionSeriesInsertRequest, CompetitionSeriesUpdateRequest>
{
    public CompetitionSeriesController(ICompetitionSeriesService service) : base(service) { }
}
