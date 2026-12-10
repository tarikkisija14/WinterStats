using WinterStats.Model.Exceptions;
using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class CountryService
    : BaseCRUDService<Country, CountryResponse, CountrySearchObject, CountryInsertRequest, CountryUpdateRequest>,
      ICountryService
{
    public CountryService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<Country> ApplyFilter(IQueryable<Country> query, CountrySearchObject search)
    {
        if (!string.IsNullOrWhiteSpace(search.Name))
            query = query.Where(c => c.Name.Contains(search.Name));

        if (!string.IsNullOrWhiteSpace(search.Code))
            query = query.Where(c => c.IocCode == search.Code || c.Iso2Code == search.Code || c.Iso3Code == search.Code);

        if (search.IsActive.HasValue)
            query = query.Where(c => c.IsActive == search.IsActive.Value);

        return query.OrderBy(c => c.Name);
    }

    protected override void BeforeInsert(Country entity, CountryInsertRequest insert)
    {
        if (_db.Countries.Any(c => c.IocCode == insert.IocCode))
            throw new ConflictException($"Country with IOC code '{insert.IocCode}' already exists.");
    }
}
