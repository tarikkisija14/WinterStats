using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class AthleteNationalityService
    : BaseCRUDService<AthleteNationality, AthleteNationalityResponse, AthleteNationalitySearchObject, AthleteNationalityInsertRequest, AthleteNationalityUpdateRequest>,
      IAthleteNationalityService
{
    public AthleteNationalityService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<AthleteNationality> ApplyFilter(IQueryable<AthleteNationality> query, AthleteNationalitySearchObject search)
    {
        if (search.AthleteId.HasValue)
            query = query.Where(x => x.AthleteId == search.AthleteId.Value);
        if (search.CountryId.HasValue)
            query = query.Where(x => x.CountryId == search.CountryId.Value);
        if (search.IsPrimary.HasValue)
            query = query.Where(x => x.IsPrimary == search.IsPrimary.Value);
        return query.OrderByDescending(x => x.ValidFrom);
    }
}
