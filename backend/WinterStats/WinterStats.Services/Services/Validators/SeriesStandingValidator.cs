using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class SeriesStandingInsertValidator : AbstractValidator<SeriesStandingInsertRequest>
{
    public SeriesStandingInsertValidator()
    {
        RuleFor(x => x.SeriesClassificationId).GreaterThan(0);
        RuleFor(x => x.AthleteId).GreaterThan(0);
        RuleFor(x => x.Rank).GreaterThan(0);
        RuleFor(x => x.RacesScored).GreaterThanOrEqualTo(0);
    }
}

public class SeriesStandingUpdateValidator : AbstractValidator<SeriesStandingUpdateRequest>
{
    public SeriesStandingUpdateValidator()
    {
        RuleFor(x => x.Rank).GreaterThan(0);
        RuleFor(x => x.RacesScored).GreaterThanOrEqualTo(0);
    }
}
