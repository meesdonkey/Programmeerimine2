using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Tournaments
{
    public class SaveTournamentCommandValidator : AbstractValidator<SaveTournamentCommand>
    {
        public SaveTournamentCommandValidator(ApplicationDbContext context)
        {
            RuleFor(command => command.Name).NotEmpty().MaximumLength(150);
            RuleFor(command => command.Id)
                .Must(id => id == null || id <= 0 || context.Tournaments.Any(item => item.Id == id))
                .WithMessage("Turniiri ei leitud.");
        }
    }
}
