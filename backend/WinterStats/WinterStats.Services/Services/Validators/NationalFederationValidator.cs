using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class NationalFederationInsertValidator : AbstractValidator<NationalFederationInsertRequest>
{
    public NationalFederationInsertValidator()
    {
        RuleFor(x => x.CountryId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Website).MaximumLength(200).When(x => x.Website != null);
    }
}

public class NationalFederationUpdateValidator : AbstractValidator<NationalFederationUpdateRequest>
{
    public NationalFederationUpdateValidator()
    {
        RuleFor(x => x.CountryId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Website).MaximumLength(200).When(x => x.Website != null);
    }
}
