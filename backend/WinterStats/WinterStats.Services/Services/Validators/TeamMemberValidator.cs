using FluentValidation;
using WinterStats.Model.Requests;

namespace WinterStats.Services.Services.Validators;

public class TeamMemberInsertValidator : AbstractValidator<TeamMemberInsertRequest>
{
    public TeamMemberInsertValidator()
    {
        RuleFor(x => x.TeamId).GreaterThan(0);
        RuleFor(x => x.AthleteId).GreaterThan(0);
        RuleFor(x => x.LeftOn).GreaterThan(x => x.JoinedOn).When(x => x.LeftOn.HasValue).WithMessage("LeftOn must be after JoinedOn.");
    }
}

public class TeamMemberUpdateValidator : AbstractValidator<TeamMemberUpdateRequest>
{
    public TeamMemberUpdateValidator()
    {
        RuleFor(x => x.LeftOn).GreaterThan(x => x.JoinedOn).When(x => x.LeftOn.HasValue).WithMessage("LeftOn must be after JoinedOn.");
    }
}
