using FluentValidation;

namespace KooliProjekt.Application.Features.Matches
{
    public class GetMatchQueryValidator : AbstractValidator<GetMatchQuery>
    {
        public GetMatchQueryValidator()
        {
            RuleFor(query => query.Id).GreaterThan(0);
        }
    }
}
