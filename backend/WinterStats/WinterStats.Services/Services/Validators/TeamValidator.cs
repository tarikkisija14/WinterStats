using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class TeamInsertValidator : AbstractValidator<TeamInsertRequest>
{
    public TeamInsertValidator()
    {
        RuleFor(x => x.CountryId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Abbreviation).MaximumLength(20).When(x => !string.IsNullOrEmpty(x.Abbreviation));
        RuleFor(x => x.SponsorName).MaximumLength(200).When(x => !string.IsNullOrEmpty(x.SponsorName));
    }
}

public class TeamUpdateValidator : AbstractValidator<TeamUpdateRequest>
{
    public TeamUpdateValidator()
    {
        RuleFor(x => x.CountryId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Abbreviation).MaximumLength(20).When(x => !string.IsNullOrEmpty(x.Abbreviation));
        RuleFor(x => x.SponsorName).MaximumLength(200).When(x => !string.IsNullOrEmpty(x.SponsorName));
    }
}
