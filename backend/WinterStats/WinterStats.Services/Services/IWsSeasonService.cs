using WinterStats.Services.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public interface IWsSeasonService
    : IBaseCRUDService<WsSeasonResponse, WsSeasonSearchObject, WsSeasonInsertRequest, WsSeasonUpdateRequest>
{
}
