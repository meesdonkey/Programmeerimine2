using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Scoreboards
{
    public class SaveScoreboardCommandHandler : IRequestHandler<SaveScoreboardCommand, OperationResult<int>>
    {
        private readonly ApplicationDbContext _context;

        public SaveScoreboardCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<int>> Handle(SaveScoreboardCommand request, CancellationToken cancellationToken)
        {
            Scoreboard scoreboard;

            if (request.Id == null || request.Id <= 0)
            {
                scoreboard = new Scoreboard();
                _context.Scoreboards.Add(scoreboard);
            }
            else
            {
                scoreboard = await _context.Scoreboards
                    .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken);

                if (scoreboard == null)
                {
                    return new OperationResult<int>().AddError("Punktirida ei leitud.");
                }
            }

            scoreboard.TournamentId = request.TournamentId;
            scoreboard.UserId = request.UserId;
            scoreboard.Score = request.Score;
            await _context.SaveChangesAsync(cancellationToken);

            return new OperationResult<int>(scoreboard.Id);
        }
    }
}
