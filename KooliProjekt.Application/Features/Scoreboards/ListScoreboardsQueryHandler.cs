using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Scoreboards
{
    public class ListScoreboardsQueryHandler : IRequestHandler<ListScoreboardsQuery, OperationResult<PagedResult<ScoreboardDto>>>
    {
        private readonly IScoreboardRepository _scoreboards;

        public ListScoreboardsQueryHandler(IScoreboardRepository scoreboards)
        {
            _scoreboards = scoreboards;
        }

        public async Task<OperationResult<PagedResult<ScoreboardDto>>> Handle(ListScoreboardsQuery request, CancellationToken cancellationToken)
        {
            var scoreboards = await _scoreboards.List(cancellationToken);
            var dtos = scoreboards
                .OrderByDescending(item => item.Score)
                .ThenBy(item => item.User.UserName)
                .Select(ToDto);

            return new OperationResult<PagedResult<ScoreboardDto>>(dtos.ToPagedResult(request.Page, request.PageSize));
        }

        internal static ScoreboardDto ToDto(Scoreboard item)
        {
            return new ScoreboardDto
            {
                Id = item.Id,
                TournamentId = item.TournamentId,
                TournamentName = item.Tournament.Name,
                UserId = item.UserId,
                UserName = item.User.UserName,
                Score = item.Score
            };
        }
    }
}
