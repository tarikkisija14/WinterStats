using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class CountryInsertValidator : AbstractValidator<CountryInsertRequest>
{
    public CountryInsertValidator()
    {
        RuleFor(x => x.IocCode).NotEmpty().MaximumLength(3).Matches("^[A-Z]{3}$").WithMessage("IocCode must be exactly 3 uppercase letters.");
        RuleFor(x => x.Iso2Code).NotEmpty().MaximumLength(2).Matches("^[A-Z]{2}$").WithMessage("Iso2Code must be exactly 2 uppercase letters.");
        RuleFor(x => x.Iso3Code).NotEmpty().MaximumLength(3).Matches("^[A-Z]{3}$").WithMessage("Iso3Code must be exactly 3 uppercase letters.");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.FlagUrl).MaximumLength(500).When(x => x.FlagUrl != null);
    }
}

public class CountryUpdateValidator : AbstractValidator<CountryUpdateRequest>
{
    public CountryUpdateValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.FlagUrl).MaximumLength(500).When(x => x.FlagUrl != null);
    }
}
