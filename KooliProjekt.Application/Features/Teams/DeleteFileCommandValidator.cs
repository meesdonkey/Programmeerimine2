using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Files;

namespace KooliProjekt.Application.Features.Teams
{
    public class DeleteFileCommandValidator : AbstractValidator<DeleteFileCommand>
    {
        public DeleteFileCommandValidator(ApplicationDbContext context)
        {
            RuleFor(command => command.TeamId).GreaterThan(0);
            RuleFor(command => command.TeamId)
                .Must(id => context.Teams.Any(item => item.Id == id))
                .WithMessage("Võistkonda ei leitud.");
            RuleFor(command => command.FileName).NotEmpty();
            RuleFor(command => command.FileName)
                .Must(name => string.IsNullOrEmpty(name) || FileStore.IsPlainFileName(name))
                .WithMessage("Failinimi ei tohi sisaldada kausta.");
        }
    }
}
