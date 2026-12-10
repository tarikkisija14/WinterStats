using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class CompetitionSeriesEditionService
    : BaseCRUDService<CompetitionSeriesEdition, CompetitionSeriesEditionResponse, CompetitionSeriesEditionSearchObject, CompetitionSeriesEditionInsertRequest, CompetitionSeriesEditionUpdateRequest>,
      ICompetitionSeriesEditionService
{
    public CompetitionSeriesEditionService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<CompetitionSeriesEdition> ApplyFilter(IQueryable<CompetitionSeriesEdition> query, CompetitionSeriesEditionSearchObject search)
    {
        if (search.CompetitionSeriesId.HasValue)
            query = query.Where(x => x.CompetitionSeriesId == search.CompetitionSeriesId.Value);
        if (search.SeasonId.HasValue)
            query = query.Where(x => x.SeasonId == search.SeasonId.Value);
        if (search.Status.HasValue)
            query = query.Where(x => x.Status == search.Status.Value);
        return query.OrderBy(x => x.SeasonId);
    }
}
