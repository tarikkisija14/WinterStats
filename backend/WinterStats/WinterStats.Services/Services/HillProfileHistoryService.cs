using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class HillProfileHistoryService
    : BaseCRUDService<HillProfileHistory, HillProfileHistoryResponse, HillProfileHistorySearchObject, HillProfileHistoryInsertRequest, HillProfileHistoryUpdateRequest>,
      IHillProfileHistoryService
{
    public HillProfileHistoryService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<HillProfileHistory> ApplyFilter(IQueryable<HillProfileHistory> query, HillProfileHistorySearchObject search)
    {
        if (search.HillId.HasValue)
            query = query.Where(x => x.HillId == search.HillId.Value);
        return query.OrderByDescending(x => x.ValidFrom);
    }
}
