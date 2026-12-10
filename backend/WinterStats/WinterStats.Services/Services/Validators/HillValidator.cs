using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class HillInsertValidator : AbstractValidator<HillInsertRequest>
{
    public HillInsertValidator()
    {
        RuleFor(x => x.VenueId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.HillSize).GreaterThan(0);
        RuleFor(x => x.KPoint).GreaterThan(0);
    }
}

public class HillUpdateValidator : AbstractValidator<HillUpdateRequest>
{
    public HillUpdateValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.HillSize).GreaterThan(0);
        RuleFor(x => x.KPoint).GreaterThan(0);
    }
}
