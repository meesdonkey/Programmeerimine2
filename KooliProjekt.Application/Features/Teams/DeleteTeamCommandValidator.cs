using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Teams
{
    public class DeleteTeamCommandValidator : AbstractValidator<DeleteTeamCommand>
    {
        public DeleteTeamCommandValidator(ApplicationDbContext context)
        {
            RuleFor(command => command.Id).GreaterThan(0);
            RuleFor(command => command.Id)
                .Must(id => context.Teams.Any(item => item.Id == id))
                .WithMessage("Võistkonda ei leitud.");
        }
    }
}
