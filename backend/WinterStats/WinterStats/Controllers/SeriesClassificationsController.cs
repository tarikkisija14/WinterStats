using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/series-classifications")]
public class SeriesClassificationsController
    : BaseController<SeriesClassificationResponse, SeriesClassificationSearchObject, SeriesClassificationInsertRequest, SeriesClassificationUpdateRequest>
{
    public SeriesClassificationsController(ISeriesClassificationService service) : base(service) { }
}
