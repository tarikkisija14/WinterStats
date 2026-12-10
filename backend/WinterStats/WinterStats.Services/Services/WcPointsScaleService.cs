using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class WcPointsScaleService
    : BaseCRUDService<WcPointsScale, WcPointsScaleResponse, WcPointsScaleSearchObject, WcPointsScaleInsertRequest, WcPointsScaleUpdateRequest>,
      IWcPointsScaleService
{
    public WcPointsScaleService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<WcPointsScale> ApplyFilter(IQueryable<WcPointsScale> query, WcPointsScaleSearchObject search)
    {
        if (search.SeasonId.HasValue)
            query = query.Where(x => x.SeasonId == search.SeasonId.Value);
        if (search.DisciplineId.HasValue)
            query = query.Where(x => x.DisciplineId == search.DisciplineId.Value);
        if (!string.IsNullOrWhiteSpace(search.EventType))
            query = query.Where(x => x.EventType == search.EventType);
        return query.OrderBy(x => x.Rank);
    }
}
