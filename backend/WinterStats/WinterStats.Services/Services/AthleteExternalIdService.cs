using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class AthleteExternalIdService
    : BaseCRUDService<AthleteExternalId, AthleteExternalIdResponse, AthleteExternalIdSearchObject, AthleteExternalIdInsertRequest, AthleteExternalIdUpdateRequest>,
      IAthleteExternalIdService
{
    public AthleteExternalIdService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<AthleteExternalId> ApplyFilter(IQueryable<AthleteExternalId> query, AthleteExternalIdSearchObject search)
    {
        if (search.AthleteId.HasValue)
            query = query.Where(x => x.AthleteId == search.AthleteId.Value);
        if (search.Provider.HasValue)
            query = query.Where(x => x.Provider == search.Provider.Value);
        return query.OrderBy(x => x.Provider);
    }

    protected override void BeforeInsert(AthleteExternalId entity, AthleteExternalIdInsertRequest insert)
    {
        if (_db.Set<AthleteExternalId>().Any(x => x.AthleteId == insert.AthleteId && x.Provider == insert.Provider && x.ValidTo == null))
            throw new WinterStats.Model.Exceptions.ConflictException($"Athlete already has an active external ID for provider '{insert.Provider}'.");
    }
}
