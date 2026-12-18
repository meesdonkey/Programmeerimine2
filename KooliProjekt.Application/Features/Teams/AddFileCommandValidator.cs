using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Files;

namespace KooliProjekt.Application.Features.Teams
{
    public class AddFileCommandValidator : AbstractValidator<AddFileCommand>
    {
        public AddFileCommandValidator(ApplicationDbContext context)
        {
            RuleFor(command => command.TeamId).GreaterThan(0);
            RuleFor(command => command.TeamId)
                .Must(id => context.Teams.Any(item => item.Id == id))
                .WithMessage("Võistkonda ei leitud.");
            RuleFor(command => command.FileName).NotEmpty();
            RuleFor(command => command.FileName)
                .Must(name => string.IsNullOrEmpty(name) || FileStore.IsPlainFileName(name))
                .WithMessage("Failinimi ei tohi sisaldada kausta.");
            RuleFor(command => command.FileName)
                .Must(name => string.IsNullOrEmpty(name) || FileStore.IsImageFileName(name))
                .WithMessage("Lubatud on png, jpg, jpeg, gif ja webp.");
            RuleFor(command => command.Content)
                .Must(content => content != null && content.Length > 0)
                .WithMessage("Fail on tühi.");
        }
    }
}
