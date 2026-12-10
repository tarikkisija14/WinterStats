using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class OfficialRecordInsertValidator : AbstractValidator<OfficialRecordInsertRequest>
{
    public OfficialRecordInsertValidator()
    {
        RuleFor(x => x.DisciplineId).GreaterThan(0);
        RuleFor(x => x.AthleteId).GreaterThan(0);
        RuleFor(x => x.EventType).NotEmpty().MaximumLength(100);
    }
}

public class OfficialRecordUpdateValidator : AbstractValidator<OfficialRecordUpdateRequest>
{
    public OfficialRecordUpdateValidator()
    {
        RuleFor(x => x.RecordValue).MaximumLength(100).When(x => x.RecordValue != null);
    }
}
