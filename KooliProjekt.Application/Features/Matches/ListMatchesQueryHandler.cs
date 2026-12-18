using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Matches
{
    public class ListMatchesQueryHandler : IRequestHandler<ListMatchesQuery, OperationResult<PagedResult<MatchDto>>>
    {
        private readonly IMatchRepository _matches;

        public ListMatchesQueryHandler(IMatchRepository matches)
        {
            _matches = matches;
        }

        public async Task<OperationResult<PagedResult<MatchDto>>> Handle(ListMatchesQuery request, CancellationToken cancellationToken)
        {
            var matches = await _matches.List(cancellationToken);
            var dtos = matches
                .OrderBy(item => item.Date)
                .ThenBy(item => item.Id)
                .Select(ToDto);

            return new OperationResult<PagedResult<MatchDto>>(dtos.ToPagedResult(request.Page, request.PageSize));
        }

        internal static MatchDto ToDto(Match item)
        {
            return new MatchDto
            {
                Id = item.Id,
                Date = item.Date,
                RoundId = item.RoundId,
                TournamentId = item.TournamentId,
                TournamentName = item.Tournament.Name,
                Team1Id = item.Team1Id,
                Team1Name = item.Team1.Name,
                Team2Id = item.Team2Id,
                Team2Name = item.Team2.Name,
                Team1Score = item.Team1Score,
                Team2Score = item.Team2Score
            };
        }
    }
}
