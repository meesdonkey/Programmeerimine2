using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Users
{
    public class DeleteUserCommandValidator : AbstractValidator<DeleteUserCommand>
    {
        public DeleteUserCommandValidator(ApplicationDbContext context)
        {
            RuleFor(command => command.Id).GreaterThan(0);
            RuleFor(command => command.Id)
                .Must(id => context.Users.Any(item => item.Id == id))
                .WithMessage("Kasutajat ei leitud.");
        }
    }
}
