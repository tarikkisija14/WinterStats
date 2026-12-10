using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class AthletePointsRankingService
    : BaseCRUDService<AthletePointsRanking, AthletePointsRankingResponse, AthletePointsRankingSearchObject, AthletePointsRankingInsertRequest, AthletePointsRankingUpdateRequest>,
      IAthletePointsRankingService
{
    public AthletePointsRankingService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<AthletePointsRanking> ApplyFilter(IQueryable<AthletePointsRanking> query, AthletePointsRankingSearchObject search)
    {
        if (search.AthleteId.HasValue)
            query = query.Where(x => x.AthleteId == search.AthleteId.Value);
        if (search.SeasonId.HasValue)
            query = query.Where(x => x.SeasonId == search.SeasonId.Value);
        if (search.DisciplineId.HasValue)
            query = query.Where(x => x.DisciplineId == search.DisciplineId.Value);
        if (search.IsFinal.HasValue)
            query = query.Where(x => x.IsFinal == search.IsFinal.Value);
        return query.OrderBy(x => x.Rank);
    }
}
