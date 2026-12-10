using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/venues")]
public class VenuesController
    : BaseController<VenueResponse, VenueSearchObject, VenueInsertRequest, VenueUpdateRequest>
{
    public VenuesController(IVenueService service) : base(service) { }
}
