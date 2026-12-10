using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class WsSeasonInsertValidator : AbstractValidator<WsSeasonInsertRequest>
{
    public WsSeasonInsertValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
        RuleFor(x => x.StartYear).InclusiveBetween(1920, 2100);
        RuleFor(x => x.EndYear).InclusiveBetween(1920, 2100)
            .GreaterThanOrEqualTo(x => x.StartYear);
        RuleFor(x => x.StartDate).NotEmpty();
        RuleFor(x => x.EndDate).NotEmpty()
            .GreaterThanOrEqualTo(x => x.StartDate);
    }
}

public class WsSeasonUpdateValidator : AbstractValidator<WsSeasonUpdateRequest>
{
    public WsSeasonUpdateValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
        RuleFor(x => x.StartYear).InclusiveBetween(1920, 2100);
        RuleFor(x => x.EndYear).InclusiveBetween(1920, 2100)
            .GreaterThanOrEqualTo(x => x.StartYear);
        RuleFor(x => x.StartDate).NotEmpty();
        RuleFor(x => x.EndDate).NotEmpty()
            .GreaterThanOrEqualTo(x => x.StartDate);
    }
}
