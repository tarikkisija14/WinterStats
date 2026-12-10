using WinterStats.Model.Responses;
using WinterStats.Model.SearchObjects;

namespace WinterStats.Services.Base;

public interface IBaseCRUDService<TResponse, TSearch, TInsert, TUpdate>
    : IBaseReadService<TResponse, TSearch>
    where TSearch : BaseSearchObject
{
    Task<TResponse> CreateAsync(TInsert insert, CancellationToken ct = default);
    Task<TResponse> UpdateAsync(int id, TUpdate update, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
