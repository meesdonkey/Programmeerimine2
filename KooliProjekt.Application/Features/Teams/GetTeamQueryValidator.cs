using FluentValidation;

namespace KooliProjekt.Application.Features.Teams
{
    public class GetTeamQueryValidator : AbstractValidator<GetTeamQuery>
    {
        public GetTeamQueryValidator()
        {
            RuleFor(query => query.Id).GreaterThan(0);
        }
    }
}
