using FluentValidation;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class ChangeMyPredictionCommand : IRequest<OperationResult<int>>, ITransactional
    {
        public int PredictionId { get; set; }
        public int Team1Score { get; set; }
        public int Team2Score { get; set; }
    }

    public class ChangeMyPredictionCommandValidator : AbstractValidator<ChangeMyPredictionCommand>
    {
        public ChangeMyPredictionCommandValidator()
        {
            RuleFor(command => command.PredictionId).GreaterThan(0);
            RuleFor(command => command.Team1Score).GreaterThanOrEqualTo(0);
            RuleFor(command => command.Team2Score).GreaterThanOrEqualTo(0);
        }
    }
}
