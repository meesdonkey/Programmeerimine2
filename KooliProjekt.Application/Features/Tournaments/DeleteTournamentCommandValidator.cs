using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Tournaments
{
    public class DeleteTournamentCommandValidator : AbstractValidator<DeleteTournamentCommand>
    {
        public DeleteTournamentCommandValidator(ApplicationDbContext context)
        {
            RuleFor(command => command.Id).GreaterThan(0);
            RuleFor(command => command.Id)
                .Must(id => context.Tournaments.Any(item => item.Id == id))
                .WithMessage("Turniiri ei leitud.");
        }
    }
}
