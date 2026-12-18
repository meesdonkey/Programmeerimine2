using FluentValidation;

namespace KooliProjekt.Application.Features.Matches
{
    public class ListMatchesQueryValidator : AbstractValidator<ListMatchesQuery>
    {
        public ListMatchesQueryValidator()
        {
            RuleFor(query => query.Page).GreaterThan(0);
            RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
        }
    }
}
