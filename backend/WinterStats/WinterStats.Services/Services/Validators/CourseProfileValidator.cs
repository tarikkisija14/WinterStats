using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class CourseProfileInsertValidator : AbstractValidator<CourseProfileInsertRequest>
{
    public CourseProfileInsertValidator()
    {
        RuleFor(x => x.VenueId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.LengthM).GreaterThan(0).When(x => x.LengthM.HasValue);
        RuleFor(x => x.TotalClimbM).GreaterThan(0).When(x => x.TotalClimbM.HasValue);
        RuleFor(x => x.MaxClimbM).GreaterThan(0).When(x => x.MaxClimbM.HasValue);
        RuleFor(x => x.HeightDifferenceM).GreaterThan(0).When(x => x.HeightDifferenceM.HasValue);
    }
}

public class CourseProfileUpdateValidator : AbstractValidator<CourseProfileUpdateRequest>
{
    public CourseProfileUpdateValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.LengthM).GreaterThan(0).When(x => x.LengthM.HasValue);
        RuleFor(x => x.TotalClimbM).GreaterThan(0).When(x => x.TotalClimbM.HasValue);
        RuleFor(x => x.MaxClimbM).GreaterThan(0).When(x => x.MaxClimbM.HasValue);
        RuleFor(x => x.HeightDifferenceM).GreaterThan(0).When(x => x.HeightDifferenceM.HasValue);
    }
}
