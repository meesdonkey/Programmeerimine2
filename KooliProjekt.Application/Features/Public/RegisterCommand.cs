using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class RegisterCommand : IRequest<OperationResult<int>>, ITransactional
    {
        public string UserName { get; set; }
        public string Password { get; set; }
    }

    public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
    {
        public RegisterCommandValidator(ApplicationDbContext context)
        {
            RuleFor(command => command.UserName).NotEmpty().MaximumLength(50);
            RuleFor(command => command.Password).NotEmpty().MaximumLength(100);
            RuleFor(command => command.UserName)
                .Must(name => string.IsNullOrEmpty(name) || !context.Users.Any(item => item.UserName == name))
                .WithMessage("See kasutajanimi on juba võetud.");
        }
    }
}
