using FluentValidation;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Scoreboards
{
    public class SaveScoreboardCommand : IRequest<OperationResult<int>>, ITransactional
    {
        public int? Id { get; set; }
        public int TournamentId { get; set; }
        public int UserId { get; set; }
        public int Score { get; set; }
    }

    public class SaveScoreboardCommandValidator : AbstractValidator<SaveScoreboardCommand>
    {
        public SaveScoreboardCommandValidator()
        {
            RuleFor(command => command.TournamentId).GreaterThan(0);
            RuleFor(command => command.UserId).GreaterThan(0);
        }
    }
}
