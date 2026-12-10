using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class SeriesClassificationInsertValidator : AbstractValidator<SeriesClassificationInsertRequest>
{
    public SeriesClassificationInsertValidator()
    {
        RuleFor(x => x.CompetitionSeriesEditionId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

public class SeriesClassificationUpdateValidator : AbstractValidator<SeriesClassificationUpdateRequest>
{
    public SeriesClassificationUpdateValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}
