using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Scoreboards
{
    public class ListScoreboardsQueryHandler : IRequestHandler<ListScoreboardsQuery, OperationResult<PagedResult<ScoreboardDto>>>
    {
        private readonly ApplicationDbContext _context;

        public ListScoreboardsQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<PagedResult<ScoreboardDto>>> Handle(ListScoreboardsQuery request, CancellationToken cancellationToken)
        {
            if (request.IsEmpty == true && request.MinScore > 0)
            {
                return new OperationResult<PagedResult<ScoreboardDto>>(PagedResult<ScoreboardDto>.Empty());
            }

            if (request.MinScore != null && request.MaxScore != null && request.MinScore > request.MaxScore)
            {
                return new OperationResult<PagedResult<ScoreboardDto>>(PagedResult<ScoreboardDto>.Empty());
            }

            var query = _context.Scoreboards.AsNoTracking();

            if (request.TournamentId != null)
            {
                query = query.Where(item => item.TournamentId == request.TournamentId);
            }

            if (request.UserId != null)
            {
                query = query.Where(item => item.UserId == request.UserId);
            }

            if (request.MinScore != null)
            {
                query = query.Where(item => item.Score >= request.MinScore);
            }

            if (request.MaxScore != null)
            {
                query = query.Where(item => item.Score <= request.MaxScore);
            }

            if (request.IsEmpty == true)
            {
                query = query.Where(item => item.Score == 0);
            }
            else if (request.IsEmpty == false)
            {
                query = query.Where(item => item.Score != 0);
            }

            var result = await query
                .OrderByDescending(item => item.Score)
                .ThenBy(item => item.User.UserName)
                .Select(item => new ScoreboardDto
                {
                    Id = item.Id,
                    TournamentId = item.TournamentId,
                    TournamentName = item.Tournament.Name,
                    UserId = item.UserId,
                    UserName = item.User.UserName,
                    Score = item.Score
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return new OperationResult<PagedResult<ScoreboardDto>>(result);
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
