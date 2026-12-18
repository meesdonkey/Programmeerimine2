using FluentValidation;

namespace KooliProjekt.Application.Features.Scoreboards
{
    public class ListScoreboardsQueryValidator : AbstractValidator<ListScoreboardsQuery>
    {
        public ListScoreboardsQueryValidator()
        {
            RuleFor(query => query.Page).GreaterThan(0);
            RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
        }
    }
}
