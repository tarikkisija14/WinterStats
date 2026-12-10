using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/data-sources")]
public class DataSourcesController
    : BaseController<DataSourceResponse, DataSourceSearchObject, DataSourceInsertRequest, DataSourceUpdateRequest>
{
    public DataSourcesController(IDataSourceService service) : base(service) { }
}
