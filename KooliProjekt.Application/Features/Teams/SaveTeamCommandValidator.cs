using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Teams
{
    public class SaveTeamCommandValidator : AbstractValidator<SaveTeamCommand>
    {
        public SaveTeamCommandValidator(ApplicationDbContext context)
        {
            RuleFor(command => command.Name).NotEmpty().MaximumLength(100);
            RuleFor(command => command.Id)
                .Must(id => id == null || id <= 0 || context.Teams.Any(item => item.Id == id))
                .WithMessage("Võistkonda ei leitud.");
        }
    }
}
