using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class SeriesStageInsertValidator : AbstractValidator<SeriesStageInsertRequest>
{
    public SeriesStageInsertValidator()
    {
        RuleFor(x => x.CompetitionSeriesEditionId).GreaterThan(0);
        RuleFor(x => x.CompetitionEditionId).GreaterThan(0);
        RuleFor(x => x.StageNumber).GreaterThan(0);
    }
}

public class SeriesStageUpdateValidator : AbstractValidator<SeriesStageUpdateRequest>
{
    public SeriesStageUpdateValidator()
    {
        RuleFor(x => x.StageNumber).GreaterThan(0);
    }
}
