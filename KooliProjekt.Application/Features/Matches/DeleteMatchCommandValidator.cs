using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Matches
{
    public class DeleteMatchCommandValidator : AbstractValidator<DeleteMatchCommand>
    {
        public DeleteMatchCommandValidator(ApplicationDbContext context)
        {
            RuleFor(command => command.Id).GreaterThan(0);
            RuleFor(command => command.Id)
                .Must(id => context.Matches.Any(item => item.Id == id))
                .WithMessage("Mängu ei leitud.");
        }
    }
}
