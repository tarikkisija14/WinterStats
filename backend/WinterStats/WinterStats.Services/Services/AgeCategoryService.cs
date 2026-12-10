using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class AgeCategoryService
    : BaseCRUDService<AgeCategory, AgeCategoryResponse, AgeCategorySearchObject, AgeCategoryInsertRequest, AgeCategoryUpdateRequest>,
      IAgeCategoryService
{
    public AgeCategoryService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<AgeCategory> ApplyFilter(IQueryable<AgeCategory> query, AgeCategorySearchObject search)
    {
        if (!string.IsNullOrWhiteSpace(search.Name))
            query = query.Where(x => x.Name.Contains(search.Name));

        if (!string.IsNullOrWhiteSpace(search.Code))
            query = query.Where(x => x.Code == search.Code);

        return query.OrderBy(x => x.Name);
    }
}
