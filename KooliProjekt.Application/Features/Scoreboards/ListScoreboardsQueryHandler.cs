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
            var result = await _context.Scoreboards
                .AsNoTracking()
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
    }
}
