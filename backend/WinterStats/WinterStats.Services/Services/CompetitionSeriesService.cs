using Microsoft.EntityFrameworkCore;
using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class CompetitionSeriesService
    : BaseCRUDService<CompetitionSeries, CompetitionSeriesResponse, CompetitionSeriesSearchObject, CompetitionSeriesInsertRequest, CompetitionSeriesUpdateRequest>,
      ICompetitionSeriesService
{
    public CompetitionSeriesService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<CompetitionSeries> ApplyFilter(IQueryable<CompetitionSeries> query, CompetitionSeriesSearchObject search)
    {
        query = query.Include(x => x.Discipline);

        if (!string.IsNullOrWhiteSpace(search.Name))
            query = query.Where(x => x.Name.Contains(search.Name));

        if (search.DisciplineId.HasValue)
            query = query.Where(x => x.DisciplineId == search.DisciplineId.Value);

        if (search.SeriesType.HasValue)
            query = query.Where(x => x.SeriesType == search.SeriesType.Value);

        return query.OrderBy(x => x.Name);
    }
}
