using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class GoverningBodyInsertValidator : AbstractValidator<GoverningBodyInsertRequest>
{
    public GoverningBodyInsertValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(10);
        RuleFor(x => x.Website).MaximumLength(200).When(x => x.Website != null);
    }
}

public class GoverningBodyUpdateValidator : AbstractValidator<GoverningBodyUpdateRequest>
{
    public GoverningBodyUpdateValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(10);
        RuleFor(x => x.Website).MaximumLength(200).When(x => x.Website != null);
    }
}
