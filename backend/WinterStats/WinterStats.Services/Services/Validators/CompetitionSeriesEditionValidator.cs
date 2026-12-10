using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class CompetitionSeriesEditionInsertValidator : AbstractValidator<CompetitionSeriesEditionInsertRequest>
{
    public CompetitionSeriesEditionInsertValidator()
    {
        RuleFor(x => x.CompetitionSeriesId).GreaterThan(0);
        RuleFor(x => x.SeasonId).GreaterThan(0);
    }
}

public class CompetitionSeriesEditionUpdateValidator : AbstractValidator<CompetitionSeriesEditionUpdateRequest>
{
    public CompetitionSeriesEditionUpdateValidator()
    {
    }
}
