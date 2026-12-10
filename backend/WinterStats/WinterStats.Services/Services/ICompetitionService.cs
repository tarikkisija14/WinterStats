using WinterStats.Services.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public interface ICompetitionService
    : IBaseCRUDService<CompetitionResponse, CompetitionSearchObject, CompetitionInsertRequest, CompetitionUpdateRequest>
{
}
