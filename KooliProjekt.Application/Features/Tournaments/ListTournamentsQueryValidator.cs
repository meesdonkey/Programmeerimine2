using FluentValidation;

namespace KooliProjekt.Application.Features.Tournaments
{
    public class ListTournamentsQueryValidator : AbstractValidator<ListTournamentsQuery>
    {
        public ListTournamentsQueryValidator()
        {
            RuleFor(query => query.Page).GreaterThan(0);
            RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
        }
    }
}
