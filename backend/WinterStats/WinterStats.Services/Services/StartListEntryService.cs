using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class StartListEntryService
    : BaseCRUDService<StartListEntry, StartListEntryResponse, StartListEntrySearchObject, StartListEntryInsertRequest, StartListEntryUpdateRequest>,
      IStartListEntryService
{
    public StartListEntryService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<StartListEntry> ApplyFilter(IQueryable<StartListEntry> query, StartListEntrySearchObject search)
    {
        if (search.StartListId.HasValue)
            query = query.Where(x => x.StartListId == search.StartListId.Value);
        if (search.AthleteId.HasValue)
            query = query.Where(x => x.AthleteId == search.AthleteId.Value);
        if (search.EntryStatus.HasValue)
            query = query.Where(x => x.EntryStatus == search.EntryStatus.Value);
        return query.OrderBy(x => x.StartNumber);
    }
}
