using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class WsSeasonService
    : BaseCRUDService<WsSeason, WsSeasonResponse, WsSeasonSearchObject, WsSeasonInsertRequest, WsSeasonUpdateRequest>,
      IWsSeasonService
{
    public WsSeasonService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<WsSeason> ApplyFilter(IQueryable<WsSeason> query, WsSeasonSearchObject search)
    {
        if (search.SeasonType.HasValue)
            query = query.Where(x => x.SeasonType == search.SeasonType.Value);

        if (search.StartYear.HasValue)
            query = query.Where(x => x.StartYear == search.StartYear.Value);

        if (search.EndYear.HasValue)
            query = query.Where(x => x.EndYear == search.EndYear.Value);

        return query.OrderByDescending(x => x.StartYear);
    }
}
