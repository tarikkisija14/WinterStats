using Mapster;
using WinterStats.Model.Exceptions;
using WinterStats.Model.SearchObjects;

namespace WinterStats.Services.Base;

public abstract class BaseCRUDService<TEntity, TResponse, TSearch, TInsert, TUpdate>
    : BaseReadService<TEntity, TResponse, TSearch>,
      IBaseCRUDService<TResponse, TSearch, TInsert, TUpdate>
    where TEntity : class, new()
    where TSearch : BaseSearchObject
{
    protected BaseCRUDService(ApplicationDbContext db) : base(db) { }

    public virtual async Task<TResponse> CreateAsync(TInsert insert, CancellationToken ct = default)
    {
        var entity = new TEntity();
        insert.Adapt(entity);
        BeforeInsert(entity, insert);
        _db.Set<TEntity>().Add(entity);
        await _db.SaveChangesAsync(ct);
        return entity.Adapt<TResponse>();
    }

    public virtual async Task<TResponse> UpdateAsync(int id, TUpdate update, CancellationToken ct = default)
    {
        var entity = await _db.Set<TEntity>().FindAsync(new object[] { id }, ct);
        if (entity is null)
            throw new NotFoundException($"{typeof(TEntity).Name} with id {id} not found.");

        update.Adapt(entity);
        BeforeUpdate(entity, update);
        await _db.SaveChangesAsync(ct);
        return entity.Adapt<TResponse>();
    }

    public virtual async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await _db.Set<TEntity>().FindAsync(new object[] { id }, ct);
        if (entity is null)
            throw new NotFoundException($"{typeof(TEntity).Name} with id {id} not found.");

        BeforeDelete(entity);
        _db.Set<TEntity>().Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    protected virtual void BeforeInsert(TEntity entity, TInsert insert) { }
    protected virtual void BeforeUpdate(TEntity entity, TUpdate update) { }
    protected virtual void BeforeDelete(TEntity entity) { }
}
