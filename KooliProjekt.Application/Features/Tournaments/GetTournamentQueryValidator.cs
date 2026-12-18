using FluentValidation;

namespace KooliProjekt.Application.Features.Tournaments
{
    public class GetTournamentQueryValidator : AbstractValidator<GetTournamentQuery>
    {
        public GetTournamentQueryValidator()
        {
            RuleFor(query => query.Id).GreaterThan(0);
        }
    }
}
