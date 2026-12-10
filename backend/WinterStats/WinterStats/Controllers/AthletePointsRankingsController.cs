using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/athlete-points-rankings")]
public class AthletePointsRankingsController
    : BaseController<AthletePointsRankingResponse, AthletePointsRankingSearchObject, AthletePointsRankingInsertRequest, AthletePointsRankingUpdateRequest>
{
    public AthletePointsRankingsController(IAthletePointsRankingService service) : base(service) { }
}
