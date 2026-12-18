using FluentValidation;

namespace KooliProjekt.Application.Features.Teams
{
    public class ListTeamsQueryValidator : AbstractValidator<ListTeamsQuery>
    {
        public ListTeamsQueryValidator()
        {
            RuleFor(query => query.Page).GreaterThan(0);
            RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
        }
    }
}
