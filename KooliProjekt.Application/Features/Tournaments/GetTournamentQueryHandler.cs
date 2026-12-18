using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Tournaments
{
    public class GetTournamentQueryHandler : IRequestHandler<GetTournamentQuery, OperationResult<TournamentDto>>
    {
        private readonly ITournamentRepository _tournaments;

        public GetTournamentQueryHandler(ITournamentRepository tournaments)
        {
            _tournaments = tournaments;
        }

        public async Task<OperationResult<TournamentDto>> Handle(GetTournamentQuery request, CancellationToken cancellationToken)
        {
            var tournament = await _tournaments.Get(request.Id, cancellationToken);
            if (tournament == null)
            {
                return new OperationResult<TournamentDto>(null);
            }

            return new OperationResult<TournamentDto>(new TournamentDto
            {
                Id = tournament.Id,
                Name = tournament.Name,
                MatchCount = tournament.Matches.Count
            });
        }
    }
}
