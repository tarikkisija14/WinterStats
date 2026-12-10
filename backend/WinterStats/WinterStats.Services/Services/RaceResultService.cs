using Microsoft.EntityFrameworkCore;
using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class RaceResultService
    : BaseCRUDService<RaceResult, RaceResultResponse, RaceResultSearchObject, RaceResultInsertRequest, RaceResultUpdateRequest>,
      IRaceResultService
{
    public RaceResultService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<RaceResult> ApplyFilter(IQueryable<RaceResult> query, RaceResultSearchObject search)
    {
        query = query.Include(x => x.Race).Include(x => x.Athlete);

        if (search.RaceId.HasValue)
            query = query.Where(x => x.RaceId == search.RaceId.Value);

        if (search.AthleteId.HasValue)
            query = query.Where(x => x.AthleteId == search.AthleteId.Value);

        if (search.Status.HasValue)
            query = query.Where(x => x.Status == search.Status.Value);

        return query.OrderBy(x => x.Rank);
    }
}
