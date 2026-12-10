using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class SeriesStageService
    : BaseCRUDService<SeriesStage, SeriesStageResponse, SeriesStageSearchObject, SeriesStageInsertRequest, SeriesStageUpdateRequest>,
      ISeriesStageService
{
    public SeriesStageService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<SeriesStage> ApplyFilter(IQueryable<SeriesStage> query, SeriesStageSearchObject search)
    {
        if (search.CompetitionSeriesEditionId.HasValue)
            query = query.Where(x => x.CompetitionSeriesEditionId == search.CompetitionSeriesEditionId.Value);
        if (search.CompetitionEditionId.HasValue)
            query = query.Where(x => x.CompetitionEditionId == search.CompetitionEditionId.Value);
        return query.OrderBy(x => x.StageNumber);
    }
}
