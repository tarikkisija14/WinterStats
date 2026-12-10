using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class WcPointsScaleInsertValidator : AbstractValidator<WcPointsScaleInsertRequest>
{
    public WcPointsScaleInsertValidator()
    {
        RuleFor(x => x.SeasonId).GreaterThan(0);
        RuleFor(x => x.DisciplineId).GreaterThan(0);
        RuleFor(x => x.EventType).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Rank).GreaterThan(0);
        RuleFor(x => x.Points).GreaterThanOrEqualTo(0);
    }
}

public class WcPointsScaleUpdateValidator : AbstractValidator<WcPointsScaleUpdateRequest>
{
    public WcPointsScaleUpdateValidator()
    {
        RuleFor(x => x.Points).GreaterThanOrEqualTo(0);
    }
}
