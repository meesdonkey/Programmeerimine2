using FluentValidation;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Predictions
{
    public class SavePredictionCommand : IRequest<OperationResult<int>>, ITransactional
    {
        public int? Id { get; set; }
        public int Team1Score { get; set; }
        public int Team2Score { get; set; }
        public int Points { get; set; }
        public int MatchId { get; set; }
        public int UserId { get; set; }
    }

    public class SavePredictionCommandValidator : AbstractValidator<SavePredictionCommand>
    {
        public SavePredictionCommandValidator()
        {
            RuleFor(command => command.MatchId).GreaterThan(0);
            RuleFor(command => command.UserId).GreaterThan(0);
        }
    }
}
