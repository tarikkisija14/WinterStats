using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/series-stages")]
public class SeriesStagesController
    : BaseController<SeriesStageResponse, SeriesStageSearchObject, SeriesStageInsertRequest, SeriesStageUpdateRequest>
{
    public SeriesStagesController(ISeriesStageService service) : base(service) { }
}
