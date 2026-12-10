using Microsoft.EntityFrameworkCore;
using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class CompetitionEditionService
    : BaseCRUDService<CompetitionEdition, CompetitionEditionResponse, CompetitionEditionSearchObject, CompetitionEditionInsertRequest, CompetitionEditionUpdateRequest>,
      ICompetitionEditionService
{
    public CompetitionEditionService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<CompetitionEdition> ApplyFilter(IQueryable<CompetitionEdition> query, CompetitionEditionSearchObject search)
    {
        query = query.Include(x => x.Competition).Include(x => x.Season).Include(x => x.Venue);

        if (search.CompetitionId.HasValue)
            query = query.Where(x => x.CompetitionId == search.CompetitionId.Value);

        if (search.SeasonId.HasValue)
            query = query.Where(x => x.SeasonId == search.SeasonId.Value);

        if (search.VenueId.HasValue)
            query = query.Where(x => x.VenueId == search.VenueId.Value);

        return query.OrderByDescending(x => x.StartDate);
    }
}
