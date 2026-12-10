using Microsoft.EntityFrameworkCore;
using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class HillService
    : BaseCRUDService<Hill, HillResponse, HillSearchObject, HillInsertRequest, HillUpdateRequest>,
      IHillService
{
    public HillService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<Hill> ApplyFilter(IQueryable<Hill> query, HillSearchObject search)
    {
        query = query.Include(x => x.Venue);

        if (search.VenueId.HasValue)
            query = query.Where(x => x.VenueId == search.VenueId.Value);

        if (!string.IsNullOrWhiteSpace(search.Name))
            query = query.Where(x => x.Name.Contains(search.Name));

        if (search.Category.HasValue)
            query = query.Where(x => x.Category == search.Category.Value);

        return query.OrderBy(x => x.Name);
    }
}
