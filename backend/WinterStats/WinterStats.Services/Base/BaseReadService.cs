using Mapster;
using Microsoft.EntityFrameworkCore;
using WinterStats.Model.Responses;
using WinterStats.Model.SearchObjects;

namespace WinterStats.Services.Base;

public abstract class BaseReadService<TEntity, TResponse, TSearch>
    : IBaseReadService<TResponse, TSearch>
    where TEntity : class
    where TSearch : BaseSearchObject
{
    protected readonly ApplicationDbContext _db;

    protected BaseReadService(ApplicationDbContext db)
    {
        _db = db;
    }

    public virtual async Task<PagedResult<TResponse>> GetPagedAsync(TSearch search, CancellationToken ct = default)
    {
        var query = _db.Set<TEntity>().AsQueryable();
        query = ApplyFilter(query, search);

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((search.Page - 1) * search.PageSize)
            .Take(search.PageSize)
            .ToListAsync(ct);

        return new PagedResult<TResponse>
        {
            Items = items.Adapt<List<TResponse>>(),
            TotalCount = total,
            Page = search.Page,
            PageSize = search.PageSize
        };
    }

    public virtual async Task<TResponse> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _db.Set<TEntity>().FindAsync(new object[] { id }, ct);
        if (entity is null)
            throw new WinterStats.Model.Exceptions.NotFoundException($"{typeof(TEntity).Name} with id {id} not found.");

        return entity.Adapt<TResponse>();
    }

    protected virtual IQueryable<TEntity> ApplyFilter(IQueryable<TEntity> query, TSearch search) => query;
}
