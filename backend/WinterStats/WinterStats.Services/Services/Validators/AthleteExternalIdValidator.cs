using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class AthleteExternalIdInsertValidator : AbstractValidator<AthleteExternalIdInsertRequest>
{
    public AthleteExternalIdInsertValidator()
    {
        RuleFor(x => x.AthleteId).GreaterThan(0);
        RuleFor(x => x.ExternalId).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ValidTo).GreaterThan(x => x.ValidFrom).When(x => x.ValidTo.HasValue && x.ValidFrom.HasValue).WithMessage("ValidTo must be after ValidFrom.");
    }
}

public class AthleteExternalIdUpdateValidator : AbstractValidator<AthleteExternalIdUpdateRequest>
{
    public AthleteExternalIdUpdateValidator()
    {
        RuleFor(x => x.ExternalId).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ValidTo).GreaterThan(x => x.ValidFrom).When(x => x.ValidTo.HasValue && x.ValidFrom.HasValue).WithMessage("ValidTo must be after ValidFrom.");
    }
}
