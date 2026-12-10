using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WinterStats.Model.Responses;
using WinterStats.Model.SearchObjects;
using WinterStats.Services.Base;

namespace WinterStats.Controllers.Base;

[ApiController]
[Authorize]
public abstract class BaseController<TResponse, TSearch, TInsert, TUpdate>
    : ControllerBase
    where TSearch : BaseSearchObject
{
    protected readonly IBaseCRUDService<TResponse, TSearch, TInsert, TUpdate> _service;

    protected BaseController(IBaseCRUDService<TResponse, TSearch, TInsert, TUpdate> service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    public virtual async Task<ActionResult<PagedResult<TResponse>>> GetPaged([FromQuery] TSearch search, CancellationToken ct)
        => Ok(await _service.GetPagedAsync(search, ct));

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public virtual async Task<ActionResult<TResponse>> GetById(int id, CancellationToken ct)
        => Ok(await _service.GetByIdAsync(id, ct));

    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    public virtual async Task<ActionResult<TResponse>> Create([FromBody] TInsert insert, CancellationToken ct)
        => Ok(await _service.CreateAsync(insert, ct));

    [HttpPut("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public virtual async Task<ActionResult<TResponse>> Update(int id, [FromBody] TUpdate update, CancellationToken ct)
        => Ok(await _service.UpdateAsync(id, update, ct));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public virtual async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }
}
