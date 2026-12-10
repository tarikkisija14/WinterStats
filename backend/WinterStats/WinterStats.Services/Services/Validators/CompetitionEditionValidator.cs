using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class CompetitionEditionInsertValidator : AbstractValidator<CompetitionEditionInsertRequest>
{
    public CompetitionEditionInsertValidator()
    {
        RuleFor(x => x.CompetitionId).GreaterThan(0);
        RuleFor(x => x.SeasonId).GreaterThan(0);
        RuleFor(x => x.OrganizerUrl).MaximumLength(500).When(x => !string.IsNullOrEmpty(x.OrganizerUrl));
        RuleFor(x => x.EndDate).GreaterThanOrEqualTo(x => x.StartDate)
            .When(x => x.StartDate.HasValue && x.EndDate.HasValue);
    }
}

public class CompetitionEditionUpdateValidator : AbstractValidator<CompetitionEditionUpdateRequest>
{
    public CompetitionEditionUpdateValidator()
    {
        RuleFor(x => x.CompetitionId).GreaterThan(0);
        RuleFor(x => x.SeasonId).GreaterThan(0);
        RuleFor(x => x.OrganizerUrl).MaximumLength(500).When(x => !string.IsNullOrEmpty(x.OrganizerUrl));
        RuleFor(x => x.EndDate).GreaterThanOrEqualTo(x => x.StartDate)
            .When(x => x.StartDate.HasValue && x.EndDate.HasValue);
    }
}
