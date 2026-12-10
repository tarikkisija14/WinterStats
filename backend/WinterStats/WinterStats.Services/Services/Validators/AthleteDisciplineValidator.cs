using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class AthleteDisciplineInsertValidator : AbstractValidator<AthleteDisciplineInsertRequest>
{
    public AthleteDisciplineInsertValidator()
    {
        RuleFor(x => x.AthleteId).GreaterThan(0);
        RuleFor(x => x.DisciplineId).GreaterThan(0);
        RuleFor(x => x.ActiveTo).GreaterThan(x => x.ActiveFrom).When(x => x.ActiveTo.HasValue && x.ActiveFrom.HasValue).WithMessage("ActiveTo must be after ActiveFrom.");
    }
}

public class AthleteDisciplineUpdateValidator : AbstractValidator<AthleteDisciplineUpdateRequest>
{
    public AthleteDisciplineUpdateValidator()
    {
        RuleFor(x => x.ActiveTo).GreaterThan(x => x.ActiveFrom).When(x => x.ActiveTo.HasValue && x.ActiveFrom.HasValue).WithMessage("ActiveTo must be after ActiveFrom.");
    }
}
