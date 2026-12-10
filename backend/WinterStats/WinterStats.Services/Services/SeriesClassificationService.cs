using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class SeriesClassificationService
    : BaseCRUDService<SeriesClassification, SeriesClassificationResponse, SeriesClassificationSearchObject, SeriesClassificationInsertRequest, SeriesClassificationUpdateRequest>,
      ISeriesClassificationService
{
    public SeriesClassificationService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<SeriesClassification> ApplyFilter(IQueryable<SeriesClassification> query, SeriesClassificationSearchObject search)
    {
        if (search.CompetitionSeriesEditionId.HasValue)
            query = query.Where(x => x.CompetitionSeriesEditionId == search.CompetitionSeriesEditionId.Value);
        if (search.Gender.HasValue)
            query = query.Where(x => x.Gender == search.Gender.Value);
        return query.OrderBy(x => x.Name);
    }
}
