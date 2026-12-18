using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Scoreboards
{
    public class GetScoreboardQueryHandler : IRequestHandler<GetScoreboardQuery, OperationResult<ScoreboardDto>>
    {
        private readonly IScoreboardRepository _scoreboards;

        public GetScoreboardQueryHandler(IScoreboardRepository scoreboards)
        {
            _scoreboards = scoreboards;
        }

        public async Task<OperationResult<ScoreboardDto>> Handle(GetScoreboardQuery request, CancellationToken cancellationToken)
        {
            var scoreboard = await _scoreboards.Get(request.Id, cancellationToken);
            if (scoreboard == null)
            {
                return new OperationResult<ScoreboardDto>(null);
            }

            return new OperationResult<ScoreboardDto>(ListScoreboardsQueryHandler.ToDto(scoreboard));
        }
    }
}
