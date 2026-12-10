using Microsoft.EntityFrameworkCore;
using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class NationsCupStandingService
    : BaseCRUDService<NationsCupStanding, NationsCupStandingResponse, NationsCupStandingSearchObject, NationsCupStandingInsertRequest, NationsCupStandingUpdateRequest>,
      INationsCupStandingService
{
    public NationsCupStandingService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<NationsCupStanding> ApplyFilter(IQueryable<NationsCupStanding> query, NationsCupStandingSearchObject search)
    {
        if (search.SeasonId.HasValue)
            query = query.Where(x => x.SeasonId == search.SeasonId.Value);
        if (search.DisciplineId.HasValue)
            query = query.Where(x => x.DisciplineId == search.DisciplineId.Value);
        return query.Include(x => x.Country).OrderBy(x => x.Rank);
    }
}
