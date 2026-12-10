using Microsoft.EntityFrameworkCore;
using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class CourseProfileService
    : BaseCRUDService<CourseProfile, CourseProfileResponse, CourseProfileSearchObject, CourseProfileInsertRequest, CourseProfileUpdateRequest>,
      ICourseProfileService
{
    public CourseProfileService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<CourseProfile> ApplyFilter(IQueryable<CourseProfile> query, CourseProfileSearchObject search)
    {
        query = query.Include(x => x.Venue);

        if (search.VenueId.HasValue)
            query = query.Where(x => x.VenueId == search.VenueId.Value);

        if (!string.IsNullOrWhiteSpace(search.Name))
            query = query.Where(x => x.Name.Contains(search.Name));

        if (search.SurfaceType.HasValue)
            query = query.Where(x => x.SurfaceType == search.SurfaceType.Value);

        return query.OrderBy(x => x.Name);
    }
}
