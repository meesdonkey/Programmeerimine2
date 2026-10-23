using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Scoreboards
{
    public class GetScoreboardQueryHandler : IRequestHandler<GetScoreboardQuery, OperationResult<ScoreboardDto>>
    {
        private readonly ApplicationDbContext _context;

        public GetScoreboardQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<ScoreboardDto>> Handle(GetScoreboardQuery request, CancellationToken cancellationToken)
        {
            var scoreboard = await _context.Scoreboards
                .AsNoTracking()
                .Where(item => item.Id == request.Id)
                .Select(item => new ScoreboardDto
                {
                    Id = item.Id,
                    TournamentId = item.TournamentId,
                    TournamentName = item.Tournament.Name,
                    UserId = item.UserId,
                    UserName = item.User.UserName,
                    Score = item.Score
                })
                .FirstOrDefaultAsync(cancellationToken);

            return new OperationResult<ScoreboardDto>(scoreboard);
        }
    }
}
