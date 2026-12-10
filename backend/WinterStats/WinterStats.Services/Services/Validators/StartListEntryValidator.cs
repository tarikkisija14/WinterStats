using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class StartListEntryInsertValidator : AbstractValidator<StartListEntryInsertRequest>
{
    public StartListEntryInsertValidator()
    {
        RuleFor(x => x.StartListId).GreaterThan(0);
        RuleFor(x => x.AthleteId).GreaterThan(0);
        RuleFor(x => x.StartNumber).GreaterThan(0).When(x => x.StartNumber.HasValue);
    }
}

public class StartListEntryUpdateValidator : AbstractValidator<StartListEntryUpdateRequest>
{
    public StartListEntryUpdateValidator()
    {
        RuleFor(x => x.StartNumber).GreaterThan(0).When(x => x.StartNumber.HasValue);
    }
}
