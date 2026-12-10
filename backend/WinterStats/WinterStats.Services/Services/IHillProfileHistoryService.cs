using WinterStats.Services.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public interface IHillProfileHistoryService
    : IBaseCRUDService<HillProfileHistoryResponse, HillProfileHistorySearchObject, HillProfileHistoryInsertRequest, HillProfileHistoryUpdateRequest>
{
}
