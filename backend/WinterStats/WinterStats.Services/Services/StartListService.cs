using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class StartListService
    : BaseCRUDService<StartList, StartListResponse, StartListSearchObject, StartListInsertRequest, StartListUpdateRequest>,
      IStartListService
{
    public StartListService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<StartList> ApplyFilter(IQueryable<StartList> query, StartListSearchObject search)
    {
        if (search.RaceId.HasValue)
            query = query.Where(x => x.RaceId == search.RaceId.Value);
        if (search.Status.HasValue)
            query = query.Where(x => x.Status == search.Status.Value);
        return query.OrderByDescending(x => x.Version);
    }
}
