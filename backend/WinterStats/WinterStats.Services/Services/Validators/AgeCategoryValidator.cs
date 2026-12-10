using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class AgeCategoryInsertValidator : AbstractValidator<AgeCategoryInsertRequest>
{
    public AgeCategoryInsertValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(20);
        RuleFor(x => x.MinAge).InclusiveBetween(0, 100).When(x => x.MinAge.HasValue);
        RuleFor(x => x.MaxAge).InclusiveBetween(0, 100).When(x => x.MaxAge.HasValue);
        RuleFor(x => x.MaxAge).GreaterThan(x => x.MinAge)
            .When(x => x.MinAge.HasValue && x.MaxAge.HasValue);
    }
}

public class AgeCategoryUpdateValidator : AbstractValidator<AgeCategoryUpdateRequest>
{
    public AgeCategoryUpdateValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(20);
        RuleFor(x => x.MinAge).InclusiveBetween(0, 100).When(x => x.MinAge.HasValue);
        RuleFor(x => x.MaxAge).InclusiveBetween(0, 100).When(x => x.MaxAge.HasValue);
        RuleFor(x => x.MaxAge).GreaterThan(x => x.MinAge)
            .When(x => x.MinAge.HasValue && x.MaxAge.HasValue);
    }
}
