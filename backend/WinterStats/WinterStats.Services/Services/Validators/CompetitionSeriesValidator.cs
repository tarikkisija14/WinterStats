using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class CompetitionSeriesInsertValidator : AbstractValidator<CompetitionSeriesInsertRequest>
{
    public CompetitionSeriesInsertValidator()
    {
        RuleFor(x => x.DisciplineId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Abbreviation).MaximumLength(20).When(x => !string.IsNullOrEmpty(x.Abbreviation));
    }
}

public class CompetitionSeriesUpdateValidator : AbstractValidator<CompetitionSeriesUpdateRequest>
{
    public CompetitionSeriesUpdateValidator()
    {
        RuleFor(x => x.DisciplineId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Abbreviation).MaximumLength(20).When(x => !string.IsNullOrEmpty(x.Abbreviation));
    }
}
