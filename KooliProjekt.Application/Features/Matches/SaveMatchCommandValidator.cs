using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Matches
{
    public class SaveMatchCommandValidator : AbstractValidator<SaveMatchCommand>
    {
        public SaveMatchCommandValidator(ApplicationDbContext context)
        {
            RuleFor(command => command.Date).NotEmpty();
            RuleFor(command => command.RoundId).GreaterThan(0);
            RuleFor(command => command.Team1Score).GreaterThanOrEqualTo(0);
            RuleFor(command => command.Team2Score).GreaterThanOrEqualTo(0);
            RuleFor(command => command.Team2Id)
                .NotEqual(command => command.Team1Id)
                .WithMessage("Mängus peab olema kaks erinevat võistkonda.");

            RuleFor(command => command.TournamentId).GreaterThan(0);
            RuleFor(command => command.TournamentId)
                .Must(id => context.Tournaments.Any(item => item.Id == id))
                .WithMessage("Turniiri ei leitud.");

            RuleFor(command => command.Team1Id).GreaterThan(0);
            RuleFor(command => command.Team1Id)
                .Must(id => context.Teams.Any(item => item.Id == id))
                .WithMessage("Esimest võistkonda ei leitud.");

            RuleFor(command => command.Team2Id).GreaterThan(0);
            RuleFor(command => command.Team2Id)
                .Must(id => context.Teams.Any(item => item.Id == id))
                .WithMessage("Teist võistkonda ei leitud.");

            RuleFor(command => command.Id)
                .Must(id => id == null || id <= 0 || context.Matches.Any(item => item.Id == id))
                .WithMessage("Mängu ei leitud.");
        }
    }
}
