using FluentValidation;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Teams
{
    public class SaveTeamCommand : IRequest<OperationResult<int>>, ITransactional
    {
        public int? Id { get; set; }
        public string Name { get; set; }
    }

    public class SaveTeamCommandValidator : AbstractValidator<SaveTeamCommand>
    {
        public SaveTeamCommandValidator()
        {
            RuleFor(command => command.Name).NotEmpty();
        }
    }
}
