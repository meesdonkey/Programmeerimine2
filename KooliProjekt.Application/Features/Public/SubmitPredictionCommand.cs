using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class SubmitPredictionCommand : IRequest<OperationResult<int>>, ITransactional
    {
        public int MatchId { get; set; }
        public int Team1Score { get; set; }
        public int Team2Score { get; set; }
    }

    public class SubmitPredictionCommandValidator : AbstractValidator<SubmitPredictionCommand>
    {
        public SubmitPredictionCommandValidator(ApplicationDbContext context)
        {
            RuleFor(command => command.Team1Score).GreaterThanOrEqualTo(0);
            RuleFor(command => command.Team2Score).GreaterThanOrEqualTo(0);
            RuleFor(command => command.MatchId).GreaterThan(0);
            RuleFor(command => command.MatchId)
                .Must(id => context.Matches.Any(item => item.Id == id))
                .WithMessage("Mängu ei leitud.");
        }
    }
}
