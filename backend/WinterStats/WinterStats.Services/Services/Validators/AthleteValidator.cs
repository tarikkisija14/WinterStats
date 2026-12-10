using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class AthleteInsertValidator : AbstractValidator<AthleteInsertRequest>
{
    public AthleteInsertValidator()
    {
        RuleFor(x => x.CountryId).GreaterThan(0);
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ProfileImageUrl).MaximumLength(500).When(x => !string.IsNullOrEmpty(x.ProfileImageUrl));
    }
}

public class AthleteUpdateValidator : AbstractValidator<AthleteUpdateRequest>
{
    public AthleteUpdateValidator()
    {
        RuleFor(x => x.CountryId).GreaterThan(0);
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ProfileImageUrl).MaximumLength(500).When(x => !string.IsNullOrEmpty(x.ProfileImageUrl));
    }
}
