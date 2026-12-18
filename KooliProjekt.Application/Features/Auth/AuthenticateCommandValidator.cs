using FluentValidation;

namespace KooliProjekt.Application.Features.Auth
{
    public class AuthenticateCommandValidator : AbstractValidator<AuthenticateCommand>
    {
        public AuthenticateCommandValidator()
        {
            RuleFor(command => command.UserName).NotEmpty().MaximumLength(50);
            RuleFor(command => command.Password).NotEmpty().MaximumLength(100);
        }
    }
}
