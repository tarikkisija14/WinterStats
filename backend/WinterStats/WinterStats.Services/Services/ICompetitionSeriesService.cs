using WinterStats.Services.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;

namespace WinterStats.Services.Services;

public interface ICompetitionSeriesService
    : IBaseCRUDService<CompetitionSeriesResponse, CompetitionSeriesSearchObject, CompetitionSeriesInsertRequest, CompetitionSeriesUpdateRequest>
{
}
