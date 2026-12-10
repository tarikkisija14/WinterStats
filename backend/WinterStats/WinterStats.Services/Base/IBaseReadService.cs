using WinterStats.Model.Responses;
using WinterStats.Model.SearchObjects;

namespace WinterStats.Services.Base;

public interface IBaseReadService<TResponse, TSearch>
    where TSearch : BaseSearchObject
{
    Task<PagedResult<TResponse>> GetPagedAsync(TSearch search, CancellationToken ct = default);
    Task<TResponse> GetByIdAsync(int id, CancellationToken ct = default);
}
