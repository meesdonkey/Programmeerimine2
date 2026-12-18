using System;
using FluentValidation;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Matches
{
    public class SaveMatchCommand : IRequest<OperationResult<int>>, ITransactional
    {
        public int? Id { get; set; }
        public DateTime Date { get; set; }
        public int TournamentId { get; set; }
        public int Team1Id { get; set; }
        public int Team2Id { get; set; }
        public int Team1Score { get; set; }
        public int Team2Score { get; set; }
        public int RoundId { get; set; }
    }

    public class SaveMatchCommandValidator : AbstractValidator<SaveMatchCommand>
    {
        public SaveMatchCommandValidator()
        {
            RuleFor(command => command.TournamentId).GreaterThan(0);
            RuleFor(command => command.Team1Id).GreaterThan(0);
            RuleFor(command => command.Team2Id).GreaterThan(0);
        }
    }
}
