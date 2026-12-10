using Microsoft.EntityFrameworkCore;
using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class VenueService
    : BaseCRUDService<Venue, VenueResponse, VenueSearchObject, VenueInsertRequest, VenueUpdateRequest>,
      IVenueService
{
    public VenueService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<Venue> ApplyFilter(IQueryable<Venue> query, VenueSearchObject search)
    {
        query = query.Include(x => x.Country);

        if (!string.IsNullOrWhiteSpace(search.Name))
            query = query.Where(x => x.Name.Contains(search.Name));

        if (search.CountryId.HasValue)
            query = query.Where(x => x.CountryId == search.CountryId.Value);

        return query.OrderBy(x => x.Name);
    }
}
