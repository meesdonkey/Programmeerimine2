using FluentValidation;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class RemoveMyPredictionCommand : IRequest<OperationResult>, ITransactional
    {
        public int PredictionId { get; set; }
    }

    public class RemoveMyPredictionCommandValidator : AbstractValidator<RemoveMyPredictionCommand>
    {
        public RemoveMyPredictionCommandValidator()
        {
            RuleFor(command => command.PredictionId).GreaterThan(0);
        }
    }
}
