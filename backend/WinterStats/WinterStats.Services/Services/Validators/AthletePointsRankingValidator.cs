using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class AthletePointsRankingInsertValidator : AbstractValidator<AthletePointsRankingInsertRequest>
{
    public AthletePointsRankingInsertValidator()
    {
        RuleFor(x => x.AthleteId).GreaterThan(0);
        RuleFor(x => x.SeasonId).GreaterThan(0);
        RuleFor(x => x.DisciplineId).GreaterThan(0);
        RuleFor(x => x.EventType).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Rank).GreaterThan(0);
        RuleFor(x => x.Points).GreaterThanOrEqualTo(0);
    }
}

public class AthletePointsRankingUpdateValidator : AbstractValidator<AthletePointsRankingUpdateRequest>
{
    public AthletePointsRankingUpdateValidator()
    {
        RuleFor(x => x.Rank).GreaterThan(0);
        RuleFor(x => x.Points).GreaterThanOrEqualTo(0);
    }
}
