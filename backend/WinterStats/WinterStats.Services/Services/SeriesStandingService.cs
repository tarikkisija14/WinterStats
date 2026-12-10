using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class SeriesStandingService
    : BaseCRUDService<SeriesStanding, SeriesStandingResponse, SeriesStandingSearchObject, SeriesStandingInsertRequest, SeriesStandingUpdateRequest>,
      ISeriesStandingService
{
    public SeriesStandingService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<SeriesStanding> ApplyFilter(IQueryable<SeriesStanding> query, SeriesStandingSearchObject search)
    {
        if (search.SeriesClassificationId.HasValue)
            query = query.Where(x => x.SeriesClassificationId == search.SeriesClassificationId.Value);
        if (search.AthleteId.HasValue)
            query = query.Where(x => x.AthleteId == search.AthleteId.Value);
        return query.OrderBy(x => x.Rank);
    }
}
