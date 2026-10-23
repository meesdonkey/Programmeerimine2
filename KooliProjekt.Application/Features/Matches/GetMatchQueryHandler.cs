using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Matches
{
    public class GetMatchQueryHandler : IRequestHandler<GetMatchQuery, OperationResult<MatchDto>>
    {
        private readonly ApplicationDbContext _context;

        public GetMatchQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<MatchDto>> Handle(GetMatchQuery request, CancellationToken cancellationToken)
        {
            var match = await _context.Matches
                .AsNoTracking()
                .Where(item => item.Id == request.Id)
                .Select(item => new MatchDto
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
                })
                .FirstOrDefaultAsync(cancellationToken);

            return new OperationResult<MatchDto>(match);
        }
    }
}
