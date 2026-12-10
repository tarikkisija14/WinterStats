using Microsoft.EntityFrameworkCore;
using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class NationalFederationService
    : BaseCRUDService<NationalFederation, NationalFederationResponse, NationalFederationSearchObject, NationalFederationInsertRequest, NationalFederationUpdateRequest>,
      INationalFederationService
{
    public NationalFederationService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<NationalFederation> ApplyFilter(IQueryable<NationalFederation> query, NationalFederationSearchObject search)
    {
        query = query.Include(x => x.Country);

        if (!string.IsNullOrWhiteSpace(search.Name))
            query = query.Where(x => x.Name.Contains(search.Name));

        if (search.CountryId.HasValue)
            query = query.Where(x => x.CountryId == search.CountryId.Value);

        return query.OrderBy(x => x.Name);
    }
}
