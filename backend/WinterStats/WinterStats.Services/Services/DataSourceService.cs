using WinterStats.Services.Base;
using WinterStats.Services.Database;
using WinterStats.Services.Database.Entities;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public class DataSourceService
    : BaseCRUDService<DataSource, DataSourceResponse, DataSourceSearchObject, DataSourceInsertRequest, DataSourceUpdateRequest>,
      IDataSourceService
{
    public DataSourceService(ApplicationDbContext db) : base(db) { }

    protected override IQueryable<DataSource> ApplyFilter(IQueryable<DataSource> query, DataSourceSearchObject search)
    {
        if (!string.IsNullOrWhiteSpace(search.Name))
            query = query.Where(x => x.Name.Contains(search.Name));

        if (search.SourceType.HasValue)
            query = query.Where(x => x.SourceType == search.SourceType.Value);

        if (search.IsActive.HasValue)
            query = query.Where(x => x.IsActive == search.IsActive.Value);

        return query.OrderBy(x => x.Name);
    }
}
