using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Users
{
    public class SaveUserCommandValidator : AbstractValidator<SaveUserCommand>
    {
        public SaveUserCommandValidator(ApplicationDbContext context)
        {
            RuleFor(command => command.UserName).NotEmpty().MaximumLength(50);
            RuleFor(command => command.Password).NotEmpty().MaximumLength(100);
            RuleFor(command => command.Id)
                .Must(id => id == null || id <= 0 || context.Users.Any(item => item.Id == id))
                .WithMessage("Kasutajat ei leitud.");
        }
    }
}
