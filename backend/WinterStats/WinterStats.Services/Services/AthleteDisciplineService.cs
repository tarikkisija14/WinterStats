using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class AthleteDisciplineService
    : BaseCRUDService<AthleteDiscipline, AthleteDisciplineResponse, AthleteDisciplineSearchObject, AthleteDisciplineInsertRequest, AthleteDisciplineUpdateRequest>,
      IAthleteDisciplineService
{
    public AthleteDisciplineService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<AthleteDiscipline> ApplyFilter(IQueryable<AthleteDiscipline> query, AthleteDisciplineSearchObject search)
    {
        if (search.AthleteId.HasValue)
            query = query.Where(x => x.AthleteId == search.AthleteId.Value);
        if (search.DisciplineId.HasValue)
            query = query.Where(x => x.DisciplineId == search.DisciplineId.Value);
        if (search.IsPrimary.HasValue)
            query = query.Where(x => x.IsPrimary == search.IsPrimary.Value);
        return query;
    }
}
