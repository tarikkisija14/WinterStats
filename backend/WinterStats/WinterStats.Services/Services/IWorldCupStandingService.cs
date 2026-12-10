using WinterStats.Services.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public interface IWorldCupStandingService
    : IBaseCRUDService<WorldCupStandingResponse, WorldCupStandingSearchObject, WorldCupStandingInsertRequest, WorldCupStandingUpdateRequest>
{
}
