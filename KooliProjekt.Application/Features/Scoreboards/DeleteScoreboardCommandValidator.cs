using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Scoreboards
{
    public class DeleteScoreboardCommandValidator : AbstractValidator<DeleteScoreboardCommand>
    {
        public DeleteScoreboardCommandValidator(ApplicationDbContext context)
        {
            RuleFor(command => command.Id).GreaterThan(0);
            RuleFor(command => command.Id)
                .Must(id => context.Scoreboards.Any(item => item.Id == id))
                .WithMessage("Punktirida ei leitud.");
        }
    }
}
