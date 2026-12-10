using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/age-categories")]
public class AgeCategoriesController
    : BaseController<AgeCategoryResponse, AgeCategorySearchObject, AgeCategoryInsertRequest, AgeCategoryUpdateRequest>
{
    public AgeCategoriesController(IAgeCategoryService service) : base(service) { }
}
