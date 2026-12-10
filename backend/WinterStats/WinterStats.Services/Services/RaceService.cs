using Microsoft.EntityFrameworkCore;
using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class RaceService
    : BaseCRUDService<Race, RaceResponse, RaceSearchObject, RaceInsertRequest, RaceUpdateRequest>,
      IRaceService
{
    public RaceService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<Race> ApplyFilter(IQueryable<Race> query, RaceSearchObject search)
    {
        query = query.Include(x => x.CompetitionEdition).Include(x => x.AgeCategory);

        if (search.CompetitionEditionId.HasValue)
            query = query.Where(x => x.CompetitionEditionId == search.CompetitionEditionId.Value);

        if (!string.IsNullOrWhiteSpace(search.Name))
            query = query.Where(x => x.Name.Contains(search.Name));

        if (search.Gender.HasValue)
            query = query.Where(x => x.Gender == search.Gender.Value);

        if (search.Status.HasValue)
            query = query.Where(x => x.Status == search.Status.Value);

        if (search.AgeCategoryId.HasValue)
            query = query.Where(x => x.AgeCategoryId == search.AgeCategoryId.Value);

        return query.OrderByDescending(x => x.ScheduledAt);
    }
}
