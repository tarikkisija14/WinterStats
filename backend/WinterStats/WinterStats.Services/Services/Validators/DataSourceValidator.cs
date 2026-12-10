using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class DataSourceInsertValidator : AbstractValidator<DataSourceInsertRequest>
{
    public DataSourceInsertValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.BaseUrl).MaximumLength(500).When(x => x.BaseUrl != null);
        RuleFor(x => x.Description).MaximumLength(1000).When(x => x.Description != null);
    }
}

public class DataSourceUpdateValidator : AbstractValidator<DataSourceUpdateRequest>
{
    public DataSourceUpdateValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.BaseUrl).MaximumLength(500).When(x => x.BaseUrl != null);
        RuleFor(x => x.Description).MaximumLength(1000).When(x => x.Description != null);
    }
}
