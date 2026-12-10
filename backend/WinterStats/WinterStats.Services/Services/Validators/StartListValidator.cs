using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class StartListInsertValidator : AbstractValidator<StartListInsertRequest>
{
    public StartListInsertValidator()
    {
        RuleFor(x => x.RaceId).GreaterThan(0);
        RuleFor(x => x.Version).GreaterThan(0);
    }
}

public class StartListUpdateValidator : AbstractValidator<StartListUpdateRequest>
{
    public StartListUpdateValidator()
    {
    }
}
