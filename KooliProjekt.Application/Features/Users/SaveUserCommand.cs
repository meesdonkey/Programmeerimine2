using FluentValidation;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Users
{
    public class SaveUserCommand : IRequest<OperationResult<int>>, ITransactional
    {
        public int? Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    }

    public class SaveUserCommandValidator : AbstractValidator<SaveUserCommand>
    {
        public SaveUserCommandValidator()
        {
            RuleFor(command => command.UserName).NotEmpty();
            RuleFor(command => command.Password).NotEmpty();
        }
    }
}
