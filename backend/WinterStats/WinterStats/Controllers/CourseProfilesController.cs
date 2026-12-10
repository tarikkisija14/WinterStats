using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/course-profiles")]
public class CourseProfilesController
    : BaseController<CourseProfileResponse, CourseProfileSearchObject, CourseProfileInsertRequest, CourseProfileUpdateRequest>
{
    public CourseProfilesController(ICourseProfileService service) : base(service) { }
}
