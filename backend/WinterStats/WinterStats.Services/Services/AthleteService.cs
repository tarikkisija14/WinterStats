using Microsoft.EntityFrameworkCore;
using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class AthleteService
    : BaseCRUDService<Athlete, AthleteResponse, AthleteSearchObject, AthleteInsertRequest, AthleteUpdateRequest>,
      IAthleteService
{
    public AthleteService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<Athlete> ApplyFilter(IQueryable<Athlete> query, AthleteSearchObject search)
    {
        query = query.Include(x => x.Country).Include(x => x.NationalFederation);

        if (!string.IsNullOrWhiteSpace(search.FirstName))
            query = query.Where(x => x.FirstName.Contains(search.FirstName));

        if (!string.IsNullOrWhiteSpace(search.LastName))
            query = query.Where(x => x.LastName.Contains(search.LastName));

        if (search.CountryId.HasValue)
            query = query.Where(x => x.CountryId == search.CountryId.Value);

        if (search.Gender.HasValue)
            query = query.Where(x => x.Gender == search.Gender.Value);

        if (search.IsActive.HasValue)
            query = query.Where(x => x.IsActive == search.IsActive.Value);

        return query.OrderBy(x => x.LastName).ThenBy(x => x.FirstName);
    }
}
