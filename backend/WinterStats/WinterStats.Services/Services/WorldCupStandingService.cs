using Microsoft.EntityFrameworkCore;
using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class WorldCupStandingService
    : BaseCRUDService<WorldCupStanding, WorldCupStandingResponse, WorldCupStandingSearchObject, WorldCupStandingInsertRequest, WorldCupStandingUpdateRequest>,
      IWorldCupStandingService
{
    public WorldCupStandingService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<WorldCupStanding> ApplyFilter(IQueryable<WorldCupStanding> query, WorldCupStandingSearchObject search)
    {
        query = query.Include(x => x.Season).Include(x => x.Athlete).Include(x => x.Discipline);

        if (search.SeasonId.HasValue)
            query = query.Where(x => x.SeasonId == search.SeasonId.Value);

        if (search.AthleteId.HasValue)
            query = query.Where(x => x.AthleteId == search.AthleteId.Value);

        if (search.DisciplineId.HasValue)
            query = query.Where(x => x.DisciplineId == search.DisciplineId.Value);

        if (search.Gender.HasValue)
            query = query.Where(x => x.Gender == search.Gender.Value);

        if (search.IsFinal.HasValue)
            query = query.Where(x => x.IsFinal == search.IsFinal.Value);

        return query.OrderBy(x => x.Rank);
    }
}
