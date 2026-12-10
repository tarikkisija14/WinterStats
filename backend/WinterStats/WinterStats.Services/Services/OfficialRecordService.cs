using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class OfficialRecordService
    : BaseCRUDService<OfficialRecord, OfficialRecordResponse, OfficialRecordSearchObject, OfficialRecordInsertRequest, OfficialRecordUpdateRequest>,
      IOfficialRecordService
{
    public OfficialRecordService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<OfficialRecord> ApplyFilter(IQueryable<OfficialRecord> query, OfficialRecordSearchObject search)
    {
        if (search.DisciplineId.HasValue)
            query = query.Where(x => x.DisciplineId == search.DisciplineId.Value);
        if (search.AthleteId.HasValue)
            query = query.Where(x => x.AthleteId == search.AthleteId.Value);
        if (search.RecordType.HasValue)
            query = query.Where(x => x.RecordType == search.RecordType.Value);
        if (search.IsActive.HasValue)
            query = query.Where(x => x.IsActive == search.IsActive.Value);
        return query.OrderBy(x => x.AchievedOn);
    }
}
