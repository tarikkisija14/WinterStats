using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class HillProfileHistoryInsertValidator : AbstractValidator<HillProfileHistoryInsertRequest>
{
    public HillProfileHistoryInsertValidator()
    {
        RuleFor(x => x.HillId).GreaterThan(0);
        RuleFor(x => x.HillSize).GreaterThan(0);
        RuleFor(x => x.KPoint).GreaterThan(0);
        RuleFor(x => x.ValidTo).GreaterThan(x => x.ValidFrom).When(x => x.ValidTo.HasValue).WithMessage("ValidTo must be after ValidFrom.");
    }
}

public class HillProfileHistoryUpdateValidator : AbstractValidator<HillProfileHistoryUpdateRequest>
{
    public HillProfileHistoryUpdateValidator()
    {
        RuleFor(x => x.HillSize).GreaterThan(0);
        RuleFor(x => x.KPoint).GreaterThan(0);
        RuleFor(x => x.ValidTo).GreaterThan(x => x.ValidFrom).When(x => x.ValidTo.HasValue).WithMessage("ValidTo must be after ValidFrom.");
    }
}
