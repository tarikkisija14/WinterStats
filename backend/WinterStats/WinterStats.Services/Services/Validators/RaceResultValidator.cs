using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class RaceResultInsertValidator : AbstractValidator<RaceResultInsertRequest>
{
    public RaceResultInsertValidator()
    {
        RuleFor(x => x.RaceId).GreaterThan(0);
        RuleFor(x => x.AthleteId).GreaterThan(0);
        RuleFor(x => x.TotalTimeMs).GreaterThan(0).When(x => x.TotalTimeMs.HasValue);
        RuleFor(x => x.TimeBehindMs).GreaterThanOrEqualTo(0).When(x => x.TimeBehindMs.HasValue);
    }
}

public class RaceResultUpdateValidator : AbstractValidator<RaceResultUpdateRequest>
{
    public RaceResultUpdateValidator()
    {
        RuleFor(x => x.RaceId).GreaterThan(0);
        RuleFor(x => x.AthleteId).GreaterThan(0);
        RuleFor(x => x.TotalTimeMs).GreaterThan(0).When(x => x.TotalTimeMs.HasValue);
        RuleFor(x => x.TimeBehindMs).GreaterThanOrEqualTo(0).When(x => x.TimeBehindMs.HasValue);
    }
}
