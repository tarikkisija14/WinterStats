using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class WorldCupStandingInsertValidator : AbstractValidator<WorldCupStandingInsertRequest>
{
    public WorldCupStandingInsertValidator()
    {
        RuleFor(x => x.SeasonId).GreaterThan(0);
        RuleFor(x => x.AthleteId).GreaterThan(0);
        RuleFor(x => x.DisciplineId).GreaterThan(0);
        RuleFor(x => x.Rank).GreaterThan(0);
        RuleFor(x => x.TotalPoints).GreaterThanOrEqualTo(0);
        RuleFor(x => x.RacesScored).GreaterThanOrEqualTo(0);
    }
}

public class WorldCupStandingUpdateValidator : AbstractValidator<WorldCupStandingUpdateRequest>
{
    public WorldCupStandingUpdateValidator()
    {
        RuleFor(x => x.SeasonId).GreaterThan(0);
        RuleFor(x => x.AthleteId).GreaterThan(0);
        RuleFor(x => x.DisciplineId).GreaterThan(0);
        RuleFor(x => x.Rank).GreaterThan(0);
        RuleFor(x => x.TotalPoints).GreaterThanOrEqualTo(0);
        RuleFor(x => x.RacesScored).GreaterThanOrEqualTo(0);
    }
}
