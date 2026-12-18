using FluentValidation;

namespace KooliProjekt.Application.Features.Scoreboards
{
    public class GetScoreboardQueryValidator : AbstractValidator<GetScoreboardQuery>
    {
        public GetScoreboardQueryValidator()
        {
            RuleFor(query => query.Id).GreaterThan(0);
        }
    }
}
