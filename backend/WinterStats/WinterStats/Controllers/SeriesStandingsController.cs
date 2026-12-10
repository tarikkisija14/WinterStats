using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/series-standings")]
public class SeriesStandingsController
    : BaseController<SeriesStandingResponse, SeriesStandingSearchObject, SeriesStandingInsertRequest, SeriesStandingUpdateRequest>
{
    public SeriesStandingsController(ISeriesStandingService service) : base(service) { }
}
