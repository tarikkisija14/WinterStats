using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class AthleteNationalityInsertValidator : AbstractValidator<AthleteNationalityInsertRequest>
{
    public AthleteNationalityInsertValidator()
    {
        RuleFor(x => x.AthleteId).GreaterThan(0);
        RuleFor(x => x.CountryId).GreaterThan(0);
        RuleFor(x => x.ValidTo).GreaterThan(x => x.ValidFrom).When(x => x.ValidTo.HasValue).WithMessage("ValidTo must be after ValidFrom.");
    }
}

public class AthleteNationalityUpdateValidator : AbstractValidator<AthleteNationalityUpdateRequest>
{
    public AthleteNationalityUpdateValidator()
    {
        RuleFor(x => x.ValidTo).GreaterThan(x => x.ValidFrom).When(x => x.ValidTo.HasValue).WithMessage("ValidTo must be after ValidFrom.");
    }
}
