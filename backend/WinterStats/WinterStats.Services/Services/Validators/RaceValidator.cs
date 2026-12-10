using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class RaceInsertValidator : AbstractValidator<RaceInsertRequest>
{
    public RaceInsertValidator()
    {
        RuleFor(x => x.CompetitionEditionId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Notes).MaximumLength(2000).When(x => !string.IsNullOrEmpty(x.Notes));
    }
}

public class RaceUpdateValidator : AbstractValidator<RaceUpdateRequest>
{
    public RaceUpdateValidator()
    {
        RuleFor(x => x.CompetitionEditionId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Notes).MaximumLength(2000).When(x => !string.IsNullOrEmpty(x.Notes));
    }
}
