using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class DisciplineService
    : BaseCRUDService<Discipline, DisciplineResponse, DisciplineSearchObject, DisciplineInsertRequest, DisciplineUpdateRequest>,
      IDisciplineService
{
    public DisciplineService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<Discipline> ApplyFilter(IQueryable<Discipline> query, DisciplineSearchObject search)
    {
        if (!string.IsNullOrWhiteSpace(search.Name))
            query = query.Where(x => x.Name.Contains(search.Name));

        if (search.Variant.HasValue)
            query = query.Where(x => x.Variant == search.Variant.Value);

        return query.OrderBy(x => x.Name);
    }
}
