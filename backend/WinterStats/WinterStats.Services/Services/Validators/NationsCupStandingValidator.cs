using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class NationsCupStandingInsertValidator : AbstractValidator<NationsCupStandingInsertRequest>
{
    public NationsCupStandingInsertValidator()
    {
        RuleFor(x => x.SeasonId).GreaterThan(0);
        RuleFor(x => x.DisciplineId).GreaterThan(0);
        RuleFor(x => x.CountryId).GreaterThan(0);
        RuleFor(x => x.Rank).GreaterThan(0);
        RuleFor(x => x.TotalPoints).GreaterThanOrEqualTo(0);
    }
}

public class NationsCupStandingUpdateValidator : AbstractValidator<NationsCupStandingUpdateRequest>
{
    public NationsCupStandingUpdateValidator()
    {
        RuleFor(x => x.Rank).GreaterThan(0);
        RuleFor(x => x.TotalPoints).GreaterThanOrEqualTo(0);
    }
}
